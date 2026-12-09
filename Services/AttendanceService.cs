using AIPESAS.Database;
using AIPESAS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace AIPESAS.Services
{
    public class AttendanceService
    {
        private readonly Database.Database _db = new Database.Database();

        public DataTable GetTodayAttendance()
        {
            string query = @"SELECT 
                                AttendanceID,
                                EmployeeID AS EmployeeCode,
                                EmployeeName,
                                Department,
                                AttendanceDate,
                                PunchIn,
                                PunchOut,
                                Status
                             FROM attendance
                             WHERE AttendanceDate = CURDATE()
                             ORDER BY PunchIn DESC";
            return _db.GetData(query);
        }

        public DataTable GetAttendanceHistory(DateTime? fromDate = null, DateTime? toDate = null, string keyword = null)
        {
            string query = @"SELECT 
                                AttendanceID,
                                EmployeeID AS EmployeeCode,
                                EmployeeName,
                                Department,
                                AttendanceDate,
                                PunchIn,
                                PunchOut,
                                Status
                             FROM attendance
                             WHERE 1=1 ";

            var cmdParams = new System.Collections.Generic.List<MySqlParameter>();

            if (fromDate.HasValue)
            {
                query += " AND AttendanceDate >= @FromDate ";
                cmdParams.Add(new MySqlParameter("@FromDate", fromDate.Value.Date));
            }

            if (toDate.HasValue)
            {
                query += " AND AttendanceDate <= @ToDate ";
                cmdParams.Add(new MySqlParameter("@ToDate", toDate.Value.Date));
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (EmployeeID LIKE @Key OR EmployeeName LIKE @Key OR Department LIKE @Key) ";
                cmdParams.Add(new MySqlParameter("@Key", "%" + keyword.Trim() + "%"));
            }

            query += " ORDER BY AttendanceDate DESC, PunchIn DESC";

            return _db.GetData(query, cmdParams.ToArray());
        }

        // ============================================================
        // AI FACE ATTENDANCE PUNCH (WITH DUPLICATE / SESSION COOLDOWN)
        // ============================================================
        public AttendancePunchResult MarkFaceAttendance(string employeeCode, string employeeName, string department)
        {
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                return new AttendancePunchResult
                {
                    Success = false,
                    PunchType = "Error",
                    Message = "Invalid Employee Code."
                };
            }

            try
            {
                // Check if an attendance record exists for this employee TODAY
                string checkQuery = @"SELECT AttendanceID, PunchIn, PunchOut 
                                      FROM attendance 
                                      WHERE EmployeeID = @EmpCode 
                                        AND AttendanceDate = CURDATE() 
                                      LIMIT 1";

                var dt = _db.GetData(checkQuery, new MySqlParameter("@EmpCode", employeeCode.Trim()));

                if (dt.Rows.Count == 0)
                {
                    // Case 1: First arrival of the day -> PUNCH IN
                    string insertQuery = @"INSERT INTO attendance 
                                           (EmployeeID, EmployeeName, Department, AttendanceDate, PunchIn, Status) 
                                           VALUES 
                                           (@Code, @Name, @Dept, CURDATE(), CURTIME(), 'Present')";

                    _db.ExecuteNonQuery(insertQuery,
                        new MySqlParameter("@Code", employeeCode.Trim()),
                        new MySqlParameter("@Name", employeeName.Trim()),
                        new MySqlParameter("@Dept", department?.Trim() ?? "General"));

                    return new AttendancePunchResult
                    {
                        Success = true,
                        PunchType = "PunchIn",
                        Message = $"Punch In recorded for {employeeName} ({employeeCode}) at {DateTime.Now:hh:mm:ss tt}"
                    };
                }
                else
                {
                    // Existing record found
                    DataRow row = dt.Rows[0];
                    int attendanceId = Convert.ToInt32(row["AttendanceID"]);
                    var punchInSpan = row["PunchIn"] != DBNull.Value ? (TimeSpan)row["PunchIn"] : TimeSpan.Zero;
                    bool hasPunchedOut = row["PunchOut"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["PunchOut"]?.ToString());

                    TimeSpan nowTime = DateTime.Now.TimeOfDay;
                    double minutesSincePunchIn = (nowTime - punchInSpan).TotalMinutes;

                    // Cooldown protection: if marked in last 2 minutes, ignore to prevent duplicate spam
                    if (minutesSincePunchIn < 2.0 && !hasPunchedOut)
                    {
                        return new AttendancePunchResult
                        {
                            Success = false,
                            PunchType = "Cooldown",
                            Message = $"Attendance already recorded recently for {employeeName}."
                        };
                    }

                    if (!hasPunchedOut && minutesSincePunchIn >= 2.0)
                    {
                        // Case 2: Punch Out
                        string updatePunchOut = @"UPDATE attendance 
                                                 SET PunchOut = CURTIME() 
                                                 WHERE AttendanceID = @AttID";

                        _db.ExecuteNonQuery(updatePunchOut, new MySqlParameter("@AttID", attendanceId));

                        return new AttendancePunchResult
                        {
                            Success = true,
                            PunchType = "PunchOut",
                            Message = $"Punch Out recorded for {employeeName} ({employeeCode}) at {DateTime.Now:hh:mm:ss tt}"
                        };
                    }
                    else
                    {
                        // Already punched in & punched out
                        return new AttendancePunchResult
                        {
                            Success = false,
                            PunchType = "Completed",
                            Message = $"Both Punch In and Punch Out already completed for today."
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                return new AttendancePunchResult
                {
                    Success = false,
                    PunchType = "Error",
                    Message = "Database Error: " + ex.Message
                };
            }
        }

        public bool SaveManualAttendance(Attendance att, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (att == null || string.IsNullOrWhiteSpace(att.EmployeeID))
            {
                errorMessage = "Valid Employee Code is required.";
                return false;
            }

            try
            {
                string query = @"INSERT INTO attendance 
                                 (EmployeeID, EmployeeName, Department, AttendanceDate, PunchIn, PunchOut, Status) 
                                 VALUES 
                                 (@Code, @Name, @Dept, @Date, @In, @Out, @Status)";

                _db.ExecuteNonQuery(query,
                    new MySqlParameter("@Code", att.EmployeeID.Trim()),
                    new MySqlParameter("@Name", att.EmployeeName?.Trim() ?? ""),
                    new MySqlParameter("@Dept", att.Department?.Trim() ?? ""),
                    new MySqlParameter("@Date", att.AttendanceDate.Date),
                    new MySqlParameter("@In", att.PunchIn.HasValue ? (object)att.PunchIn.Value : DBNull.Value),
                    new MySqlParameter("@Out", att.PunchOut.HasValue ? (object)att.PunchOut.Value : DBNull.Value),
                    new MySqlParameter("@Status", string.IsNullOrEmpty(att.Status) ? "Present" : att.Status));

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public bool UpdateAttendance(Attendance att, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (att == null || att.AttendanceID <= 0)
            {
                errorMessage = "Valid Attendance record ID is required.";
                return false;
            }

            try
            {
                string query = @"UPDATE attendance 
                                 SET EmployeeName = @Name,
                                     Department = @Dept,
                                     AttendanceDate = @Date,
                                     PunchIn = @In,
                                     PunchOut = @Out,
                                     Status = @Status
                                 WHERE AttendanceID = @AttID";

                int rows = _db.ExecuteNonQuery(query,
                    new MySqlParameter("@AttID", att.AttendanceID),
                    new MySqlParameter("@Name", att.EmployeeName?.Trim() ?? ""),
                    new MySqlParameter("@Dept", att.Department?.Trim() ?? ""),
                    new MySqlParameter("@Date", att.AttendanceDate.Date),
                    new MySqlParameter("@In", att.PunchIn.HasValue ? (object)att.PunchIn.Value : DBNull.Value),
                    new MySqlParameter("@Out", att.PunchOut.HasValue ? (object)att.PunchOut.Value : DBNull.Value),
                    new MySqlParameter("@Status", string.IsNullOrEmpty(att.Status) ? "Present" : att.Status));

                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public bool DeleteAttendance(int attendanceId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                string query = "DELETE FROM attendance WHERE AttendanceID = @ID";
                int rows = _db.ExecuteNonQuery(query, new MySqlParameter("@ID", attendanceId));
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public void GetTodayStats(out int presentCount, out int absentCount, out int totalCount)
        {
            presentCount = 0;
            absentCount = 0;
            totalCount = 0;

            try
            {
                string totalQuery = "SELECT COUNT(*) FROM employees WHERE Status = 'Active'";
                object totalRes = _db.ExecuteScalar(totalQuery);
                totalCount = totalRes != null ? Convert.ToInt32(totalRes) : 0;

                string presentQuery = @"SELECT COUNT(DISTINCT EmployeeID) 
                                        FROM attendance 
                                        WHERE AttendanceDate = CURDATE() AND Status = 'Present'";
                object presentRes = _db.ExecuteScalar(presentQuery);
                presentCount = presentRes != null ? Convert.ToInt32(presentRes) : 0;

                absentCount = Math.Max(0, totalCount - presentCount);
            }
            catch { }
        }
    }

    public class AttendancePunchResult
    {
        public bool Success { get; set; }
        public string PunchType { get; set; } // PunchIn, PunchOut, Cooldown, Completed, Error
        public string Message { get; set; }
    }
}

using AIPESAS.Database;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.IO;
using System.Text;

namespace AIPESAS.Services
{
    public class ReportService
    {
        private readonly Database.Database _db = new Database.Database();

        public DataTable GetDailyReport(DateTime date)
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
                             WHERE AttendanceDate = @Date
                             ORDER BY EmployeeID ASC, PunchIn ASC";

            return _db.GetData(query, new MySqlParameter("@Date", date.Date));
        }

        public DataTable GetMonthlyReport(int month, int year)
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
                             WHERE MONTH(AttendanceDate) = @Month
                               AND YEAR(AttendanceDate) = @Year
                             ORDER BY AttendanceDate ASC, EmployeeID ASC";

            return _db.GetData(query,
                new MySqlParameter("@Month", month),
                new MySqlParameter("@Year", year));
        }

        public DataTable GetEmployeeReport(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode)) return new DataTable();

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
                             WHERE EmployeeID = @Code
                             ORDER BY AttendanceDate DESC";

            return _db.GetData(query, new MySqlParameter("@Code", employeeCode.Trim()));
        }

        public bool ExportToCsv(DataTable dt, string filePath, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (dt == null || dt.Rows.Count == 0)
            {
                errorMessage = "No data available to export.";
                return false;
            }

            try
            {
                var sb = new StringBuilder();

                // Headers
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sb.Append("\"" + dt.Columns[i].ColumnName.Replace("\"", "\"\"") + "\"");
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();

                // Rows
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string val = row[i]?.ToString() ?? "";
                        if (row[i] is DateTime dtVal)
                        {
                            val = dtVal.ToString("yyyy-MM-dd");
                        }
                        sb.Append("\"" + val.Replace("\"", "\"\"") + "\"");
                        if (i < dt.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Export Error: " + ex.Message;
                return false;
            }
        }
    }
}

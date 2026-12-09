using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIPESAS.Reports
{
    public class DailyReport
    {
        private readonly string connectionString =
            "server=localhost;database=SAS;uid=root;pwd=root;";

        public DataTable GetDailyAttendance(DateTime reportDate)
        {
            DataTable table = new DataTable();

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT
                        EmployeeCode,
                        EmployeeName,
                        Department,
                        AttendanceDate,
                        PunchIn,
                        PunchOut,
                        Status
                    FROM Attendance
                    WHERE AttendanceDate = @ReportDate
                    ORDER BY EmployeeCode";

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReportDate", reportDate.Date);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    adapter.Fill(table);
                }
            }

            return table;
        }

        public int GetPresentCount(DateTime reportDate)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT COUNT(*) FROM Attendance
                                 WHERE AttendanceDate=@Date
                                 AND Status='Present'";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Date", reportDate.Date);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int GetAbsentCount(DateTime reportDate)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT COUNT(*) FROM Attendance
                                 WHERE AttendanceDate=@Date
                                 AND Status='Absent'";

                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Date", reportDate.Date);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public int GetTotalEmployees()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM Employees";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
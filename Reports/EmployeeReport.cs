using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIPESAS.Reports
{
    public class EmployeeReport
    {
        private readonly string connectionString =
            "server=localhost;database=SAS;uid=root;pwd=root;";

        // Get Attendance Report for One Employee
        public DataTable GetEmployeeReport(string employeeCode)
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
                    WHERE EmployeeCode = @EmployeeCode
                    ORDER BY AttendanceDate DESC";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeCode", employeeCode);

                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
            }

            return table;
        }

        // Total Days Present
        public int GetPresentDays(string employeeCode)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM Attendance
                      WHERE EmployeeCode=@EmployeeCode
                      AND Status='Present'";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeCode", employeeCode);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Total Days Absent
        public int GetAbsentDays(string employeeCode)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM Attendance
                      WHERE EmployeeCode=@EmployeeCode
                      AND Status='Absent'";

                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeCode", employeeCode);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Attendance Percentage
        public double GetAttendancePercentage(string employeeCode)
        {
            int present = GetPresentDays(employeeCode);
            int absent = GetAbsentDays(employeeCode);

            int total = present + absent;

            if (total == 0)
                return 0;

            return (double)present / total * 100;
        }
    }
}
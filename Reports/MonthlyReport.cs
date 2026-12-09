using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIPESAS.Reports
{
    public class MonthlyReport
    {
        private readonly string connectionString =
            "server=localhost;database=SAS;uid=root;pwd=root;";

        // Monthly Attendance Report
        public DataTable GetMonthlyReport(int month, int year)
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
                    WHERE MONTH(AttendanceDate)=@Month
                    AND YEAR(AttendanceDate)=@Year
                    ORDER BY EmployeeCode, AttendanceDate";

                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Month", month);
                command.Parameters.AddWithValue("@Year", year);

                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
            }

            return table;
        }

        // Total Present
        public int GetTotalPresent(int month, int year)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM Attendance
                      WHERE MONTH(AttendanceDate)=@Month
                      AND YEAR(AttendanceDate)=@Year
                      AND Status='Present'";

                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Month", month);
                command.Parameters.AddWithValue("@Year", year);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Total Absent
        public int GetTotalAbsent(int month, int year)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query =
                    @"SELECT COUNT(*)
                      FROM Attendance
                      WHERE MONTH(AttendanceDate)=@Month
                      AND YEAR(AttendanceDate)=@Year
                      AND Status='Absent'";

                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Month", month);
                command.Parameters.AddWithValue("@Year", year);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Total Employees
        public int GetTotalEmployees()
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM Employees";

                MySqlCommand command = new MySqlCommand(query, connection);

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // Attendance Percentage
        public double GetAttendancePercentage(int month, int year)
        {
            int present = GetTotalPresent(month, year);
            int absent = GetTotalAbsent(month, year);

            int total = present + absent;

            if (total == 0)
                return 0;

            return (double)present / total * 100;
        }
    }
}

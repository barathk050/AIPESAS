using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Data;

namespace AIPESAS.Database
{
    public class Database
    {
        private static string _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    try
                    {
                        var setting = ConfigurationManager.ConnectionStrings["SASDatabase"];
                        if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
                        {
                            _connectionString = setting.ConnectionString;
                        }
                    }
                    catch { }

                    if (string.IsNullOrEmpty(_connectionString))
                    {
                        _connectionString = "server=localhost;database=sas;uid=root;pwd=root;charset=utf8mb4;";
                    }
                }
                return _connectionString;
            }
            set
            {
                _connectionString = value;
            }
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        public bool OpenConnection(MySqlConnection con)
        {
            try
            {
                if (con != null && con.State == ConnectionState.Closed)
                    con.Open();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database Connection Error: " + ex.Message);
                return false;
            }
        }

        public void CloseConnection(MySqlConnection con)
        {
            try
            {
                if (con != null && con.State == ConnectionState.Open)
                    con.Close();
            }
            catch { }
        }

        public static bool TestConnection(out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var con = new MySqlConnection(ConnectionString))
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public static bool InitializeSchema(out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var configuredBuilder = new MySqlConnectionStringBuilder(ConnectionString);
                string databaseName = configuredBuilder.Database;
                if (string.IsNullOrWhiteSpace(databaseName))
                    throw new InvalidOperationException("The MySQL connection string must specify a database name.");

                var serverBuilder = new MySqlConnectionStringBuilder(ConnectionString)
                {
                    Database = string.Empty
                };

                using (var serverConnection = new MySqlConnection(serverBuilder.ConnectionString))
                {
                    serverConnection.Open();
                    using (var command = serverConnection.CreateCommand())
                    {
                        command.CommandText = $"CREATE DATABASE IF NOT EXISTS `{databaseName.Replace("`", "``")}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;";
                        command.ExecuteNonQuery();
                    }
                }

                using (var connection = new MySqlConnection(ConnectionString))
                {
                    connection.Open();
                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
CREATE TABLE IF NOT EXISTS employees (
    ID INT NOT NULL AUTO_INCREMENT,
    EmployeeCode VARCHAR(50) NOT NULL,
    EmployeeName VARCHAR(150) NOT NULL,
    Department VARCHAR(100) NULL,
    Designation VARCHAR(100) NULL,
    Gender VARCHAR(20) NULL,
    PhoneNumber VARCHAR(30) NULL,
    Email VARCHAR(150) NULL,
    Address VARCHAR(500) NULL,
    DateJoined DATE NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    FaceImagePath VARCHAR(500) NULL,
    IsFaceEnrolled TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (ID),
    UNIQUE KEY UX_Employees_EmployeeCode (EmployeeCode)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS attendance (
    AttendanceID INT NOT NULL AUTO_INCREMENT,
    EmployeeID VARCHAR(50) NOT NULL,
    EmployeeName VARCHAR(150) NOT NULL,
    Department VARCHAR(100) NULL,
    AttendanceDate DATE NOT NULL,
    PunchIn TIME NULL,
    PunchOut TIME NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Present',
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (AttendanceID),
    KEY IX_Attendance_EmployeeDate (EmployeeID, AttendanceDate),
    KEY IX_Attendance_Date (AttendanceDate)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS users (
    UserID INT NOT NULL AUTO_INCREMENT,
    Username VARCHAR(50) NOT NULL,
    Password VARCHAR(255) NOT NULL,
    Role VARCHAR(50) NOT NULL DEFAULT 'Administrator',
    PRIMARY KEY (UserID),
    UNIQUE KEY UX_Users_Username (Username)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS FaceImages (
    FaceImageID INT NOT NULL AUTO_INCREMENT,
    EmployeeID VARCHAR(50) NOT NULL,
    EmployeeName VARCHAR(150) NOT NULL,
    Department VARCHAR(100) NULL,
    ImagePath VARCHAR(500) NOT NULL,
    CaptureDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (FaceImageID),
    KEY IX_FaceImages_EmployeeID (EmployeeID),
    KEY IX_FaceImages_CaptureDate (CaptureDate)
) ENGINE=InnoDB;

INSERT INTO users (Username, Password, Role)
SELECT 'admin', 'admin123', 'Administrator'
WHERE NOT EXISTS (SELECT 1 FROM users WHERE Username = 'admin');";
                        command.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                System.Diagnostics.Debug.WriteLine("Database Schema Initialization Error: " + ex);
                return false;
            }
        }

        // ==========================================
        // PARAMETERIZED NON-QUERY (INSERT/UPDATE/DELETE)
        // ==========================================
        public int ExecuteNonQuery(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // Legacy non-parameterized overload
        public int ExecuteQuery(string query)
        {
            return ExecuteNonQuery(query);
        }

        // ==========================================
        // PARAMETERIZED DATA TABLE (SELECT)
        // ==========================================
        public DataTable GetData(string query, params MySqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);

                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(table);
                    }
                }
            }
            return table;
        }

        // ==========================================
        // PARAMETERIZED SCALAR
        // ==========================================
        public object ExecuteScalar(string query, params MySqlParameter[] parameters)
        {
            using (MySqlConnection con = GetConnection())
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}

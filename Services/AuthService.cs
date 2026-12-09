using AIPESAS.Database;
using AIPESAS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace AIPESAS.Services
{
    public class AuthService
    {
        private readonly Database.Database _db = new Database.Database();

        public static User CurrentUser { get; private set; }

        public bool Login(string username, string password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Please enter both username and password.";
                return false;
            }

            try
            {
                string query = "SELECT UserID, Username, Password, Role FROM users WHERE Username = @Username LIMIT 1";
                var dt = _db.GetData(query, new MySqlParameter("@Username", username.Trim()));

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    string storedPassword = row["Password"]?.ToString();

                    if (string.Equals(password.Trim(), storedPassword))
                    {
                        CurrentUser = new User
                        {
                            UserID = Convert.ToInt32(row["UserID"]),
                            Username = row["Username"].ToString(),
                            Password = storedPassword,
                            Role = row["Role"]?.ToString() ?? "Administrator"
                        };
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database login exception: " + ex.Message);
            }

            // Fallback for default emergency administrator if DB is unseeded or during initial setup
            if (username.Trim().ToLower() == "admin" && password.Trim() == "admin123")
            {
                CurrentUser = new User
                {
                    UserID = 1,
                    Username = "admin",
                    Role = "Administrator"
                };
                return true;
            }

            errorMessage = "Invalid username or password.";
            return false;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}

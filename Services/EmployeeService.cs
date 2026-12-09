using AIPESAS.Database;
using AIPESAS.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace AIPESAS.Services
{
    public class EmployeeService
    {
        private readonly Database.Database _db = new Database.Database();

        public DataTable GetAllEmployees()
        {
            string query = @"SELECT 
                                ID, 
                                EmployeeCode, 
                                EmployeeName, 
                                Department, 
                                Designation, 
                                Gender, 
                                PhoneNumber, 
                                Email, 
                                Address, 
                                DateJoined, 
                                Status 
                             FROM employees 
                             ORDER BY EmployeeCode ASC";
            return _db.GetData(query);
        }

        public Employee GetEmployeeByCode(string employeeCode)
        {
            if (string.IsNullOrWhiteSpace(employeeCode)) return null;

            string query = @"SELECT * FROM employees WHERE EmployeeCode = @Code LIMIT 1";
            var dt = _db.GetData(query, new MySqlParameter("@Code", employeeCode.Trim()));

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return MapRowToEmployee(row);
        }

        public bool AddEmployee(Employee emp, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (emp == null)
            {
                errorMessage = "Employee data cannot be null.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(emp.EmployeeCode))
            {
                errorMessage = "Employee Code is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(emp.EmployeeName))
            {
                errorMessage = "Employee Name is required.";
                return false;
            }

            try
            {
                // Check if employee code already exists
                string checkQuery = "SELECT COUNT(*) FROM employees WHERE EmployeeCode = @Code";
                int count = Convert.ToInt32(_db.ExecuteScalar(checkQuery, new MySqlParameter("@Code", emp.EmployeeCode.Trim())));
                if (count > 0)
                {
                    errorMessage = $"Employee Code '{emp.EmployeeCode}' already exists.";
                    return false;
                }

                string insertQuery = @"INSERT INTO employees 
                                       (EmployeeCode, EmployeeName, Department, Designation, Gender, PhoneNumber, Email, Address, DateJoined, Status)
                                       VALUES 
                                       (@Code, @Name, @Dept, @Desig, @Gender, @Phone, @Email, @Address, @DateJoined, @Status)";

                _db.ExecuteNonQuery(insertQuery,
                    new MySqlParameter("@Code", emp.EmployeeCode.Trim()),
                    new MySqlParameter("@Name", emp.EmployeeName.Trim()),
                    new MySqlParameter("@Dept", emp.Department?.Trim() ?? ""),
                    new MySqlParameter("@Desig", emp.Designation?.Trim() ?? ""),
                    new MySqlParameter("@Gender", emp.Gender?.Trim() ?? "Male"),
                    new MySqlParameter("@Phone", emp.PhoneNumber?.Trim() ?? ""),
                    new MySqlParameter("@Email", emp.Email?.Trim() ?? ""),
                    new MySqlParameter("@Address", emp.Address?.Trim() ?? ""),
                    new MySqlParameter("@DateJoined", emp.DateJoined.HasValue ? emp.DateJoined.Value.Date : DateTime.Today),
                    new MySqlParameter("@Status", string.IsNullOrEmpty(emp.Status) ? "Active" : emp.Status));

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public bool UpdateEmployee(Employee emp, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (emp == null || string.IsNullOrWhiteSpace(emp.EmployeeCode))
            {
                errorMessage = "Valid Employee Code is required.";
                return false;
            }

            try
            {
                string updateQuery = @"UPDATE employees 
                                       SET EmployeeName = @Name,
                                           Department = @Dept,
                                           Designation = @Desig,
                                           Gender = @Gender,
                                           PhoneNumber = @Phone,
                                           Email = @Email,
                                           Address = @Address,
                                           Status = @Status
                                       WHERE EmployeeCode = @Code";

                int rows = _db.ExecuteNonQuery(updateQuery,
                    new MySqlParameter("@Code", emp.EmployeeCode.Trim()),
                    new MySqlParameter("@Name", emp.EmployeeName.Trim()),
                    new MySqlParameter("@Dept", emp.Department?.Trim() ?? ""),
                    new MySqlParameter("@Desig", emp.Designation?.Trim() ?? ""),
                    new MySqlParameter("@Gender", emp.Gender?.Trim() ?? "Male"),
                    new MySqlParameter("@Phone", emp.PhoneNumber?.Trim() ?? ""),
                    new MySqlParameter("@Email", emp.Email?.Trim() ?? ""),
                    new MySqlParameter("@Address", emp.Address?.Trim() ?? ""),
                    new MySqlParameter("@Status", string.IsNullOrEmpty(emp.Status) ? "Active" : emp.Status));

                if (rows > 0) return true;

                errorMessage = "Employee record not found to update.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public bool DeleteEmployee(string employeeCode, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (string.IsNullOrWhiteSpace(employeeCode))
            {
                errorMessage = "Please specify an Employee Code to delete.";
                return false;
            }

            try
            {
                string query = "DELETE FROM employees WHERE EmployeeCode = @Code";
                int rows = _db.ExecuteNonQuery(query, new MySqlParameter("@Code", employeeCode.Trim()));
                return rows > 0;
            }
            catch (Exception ex)
            {
                errorMessage = "Database Error: " + ex.Message;
                return false;
            }
        }

        public DataTable SearchEmployees(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return GetAllEmployees();

            string query = @"SELECT 
                                ID, 
                                EmployeeCode, 
                                EmployeeName, 
                                Department, 
                                Designation, 
                                Gender, 
                                PhoneNumber, 
                                Email, 
                                Address, 
                                DateJoined, 
                                Status 
                             FROM employees 
                             WHERE EmployeeCode LIKE @Key 
                                OR EmployeeName LIKE @Key 
                                OR Department LIKE @Key 
                                OR Designation LIKE @Key
                             ORDER BY EmployeeCode ASC";

            return _db.GetData(query, new MySqlParameter("@Key", "%" + keyword.Trim() + "%"));
        }

        public int GetTotalEmployeesCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM employees WHERE Status = 'Active'";
                object res = _db.ExecuteScalar(query);
                return res != null ? Convert.ToInt32(res) : 0;
            }
            catch
            {
                return 0;
            }
        }

        private Employee MapRowToEmployee(DataRow row)
        {
            return new Employee
            {
                ID = row.Table.Columns.Contains("ID") && row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0,
                EmployeeCode = row["EmployeeCode"]?.ToString(),
                EmployeeName = row["EmployeeName"]?.ToString(),
                Department = row["Department"]?.ToString(),
                Designation = row["Designation"]?.ToString(),
                Gender = row.Table.Columns.Contains("Gender") ? row["Gender"]?.ToString() : "Male",
                PhoneNumber = row.Table.Columns.Contains("PhoneNumber") ? row["PhoneNumber"]?.ToString() : "",
                Email = row.Table.Columns.Contains("Email") ? row["Email"]?.ToString() : "",
                Address = row.Table.Columns.Contains("Address") ? row["Address"]?.ToString() : "",
                DateJoined = row.Table.Columns.Contains("DateJoined") && row["DateJoined"] != DBNull.Value ? Convert.ToDateTime(row["DateJoined"]) : (DateTime?)null,
                Status = row.Table.Columns.Contains("Status") ? row["Status"]?.ToString() : "Active"
            };
        }
    }
}

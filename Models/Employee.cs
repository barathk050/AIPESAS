using System;

namespace AIPESAS.Models
{
    public class Employee
    {
        // Primary Key (Database auto-increment ID)
        public int ID { get; set; }

        // Employee Unique Identification Code (e.g. EMP001)
        public string EmployeeCode { get; set; }

        // Full Name
        public string EmployeeName { get; set; }

        // Organization Info
        public string Department { get; set; }
        public string Designation { get; set; }
        public string Gender { get; set; }

        // Contact Info
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        // Employment & Face Recognition
        public DateTime? DateJoined { get; set; }
        public string Status { get; set; }
        public string FaceImagePath { get; set; }
        public bool IsFaceEnrolled { get; set; }

        public bool IsActive
        {
            get => string.Equals(Status, "Active", StringComparison.OrdinalIgnoreCase);
            set => Status = value ? "Active" : "Inactive";
        }

        public Employee()
        {
            DateJoined = DateTime.Now;
            Status = "Active";
            Gender = "Male";
        }
    }
}
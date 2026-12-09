using System;

namespace AIPESAS.Models
{
    public class Attendance
    {
        // Primary Key
        public int AttendanceID { get; set; }

        // Employee Reference
        public string EmployeeID { get; set; } // Stores EmployeeCode (e.g. EMP001)
        public string EmployeeName { get; set; }
        public string Department { get; set; }

        // Attendance Timestamps
        public DateTime AttendanceDate { get; set; }
        public TimeSpan? PunchIn { get; set; }
        public TimeSpan? PunchOut { get; set; }

        // Status: Present, Absent, Late, Half Day, Leave
        public string Status { get; set; }
        public DateTime? CreatedAt { get; set; }

        public Attendance()
        {
            AttendanceDate = DateTime.Today;
            Status = "Present";
            PunchIn = DateTime.Now.TimeOfDay;
        }
    }
}
namespace WorkforceHub.Core.Entities
{
    // Represents a leave request raised by an employee.
    public class Leave
    {
        public int LeaveId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime AppliedDate { get; set; }

        // Foreign Key
        public int EmployeeId { get; set; }

        // Navigation Property
        public Employee? Employee { get; set; }
    }
}
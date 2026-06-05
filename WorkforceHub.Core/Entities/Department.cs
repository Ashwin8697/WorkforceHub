namespace WorkforceHub.Core.Entities
{
    // Represents a business department within the organization.
    public class Department
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;
    }
}
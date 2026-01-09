namespace EmployeeAdminPortal.Models
{
    public class UpdateEmployeeDTO
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        public required string Salary { get; set; }
    }
}

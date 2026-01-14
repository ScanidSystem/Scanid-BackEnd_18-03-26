namespace ScanidSystem.Models
{
    public class CompanyStaffDto
    {
        public long StaffId { get; set; }
        public string StaffName { get; set; } = string.Empty;
        public string StaffEmail { get; set; } = string.Empty;
        public string? ContactNumber { get; set; }
        public string? Designation { get; set; }
        public DateTime JoiningDate { get; set; }
        public bool IsActive { get; set; }
        public string? ErrorMessage { get; set; } = string.Empty;
    }
}

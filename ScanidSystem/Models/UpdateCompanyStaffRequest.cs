namespace ScanidSystem.Models
{
    public class UpdateCompanyStaffRequest
    {
        public string StaffName { get; set; } = string.Empty;
        public string? StaffAddress { get; set; }
        public string? ContactNumber { get; set; }
        public string? Designation { get; set; }
    }
}

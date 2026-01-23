namespace ScanidSystem.Models
{
    public class AddCompanyStaffRequest
    {
        public string StaffName { get; set; } = string.Empty;
        public string StaffEmail { get; set; } = string.Empty;
        public string? StaffAddress { get; set; }
        public string? ContactNumber { get; set; }
        public DateTime JoiningDate { get; set; }
        public string? Designation { get; set; }
        public int RoleId { get; set; }
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
    }
}

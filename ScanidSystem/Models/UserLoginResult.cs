namespace ScanidSystem.Models
{
    public class UserLoginResult
    {
       public long? UserId { get; set; }
       public string? Email { get; set; }
       public long? role_id { get; set; }
       public long? schoolid { get; set; }
       public string? section_type_name { get; set; }
       public long? section_type_id { get; set; }
    }
}

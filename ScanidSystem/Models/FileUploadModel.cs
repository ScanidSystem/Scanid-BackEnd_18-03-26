using System.ComponentModel.DataAnnotations;

namespace ScanidSystem.Models
{
    public class FileUploadModel
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "File Name")]
        public string? FileName { get; set; }

        [Display(Name = "File Path")]
        public string? FilePath { get; set; }

        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Message")]
        public string? Message { get; set; }
        [Display(Name = "Email")]
        public string? Email { get; set; }

        public string? SchoolName { get; set; }

        public int UnseenCount { get; set; } = 0;
        public int DownloadCount { get; set; } = 0;
    }
}

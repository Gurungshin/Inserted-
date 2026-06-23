using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agency_Details.Models
{
    public class AgencyDetails
    {
        public int ID { get; set; }

        [Required]
        public string AgencyName { get; set; }

        [Required]
        public string OwnerName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string MobileNumber { get; set; }

        public string? AlternateNumber { get; set; }

        public string? StreetAddress { get; set; }

        public string? OfficeNo { get; set; }

        public string? Landmark { get; set; }

        public string? District { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Pincode { get; set; }

        public string? Country { get; set; }

        // This will store only the file name/path in SQL Server
        public string? LogoUpload { get; set; }

        // This is used only for file upload
        [NotMapped]
        public IFormFile? LogoFile { get; set; }

        [Required]
        public string Password { get; set; }

        public string? PanName { get; set; }

        public string? PanNumber { get; set; }

        public string? GstName { get; set; }

        public string? GstNumber { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

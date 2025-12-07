using Fall2025_Final_Humbuckers.Services;
using System.ComponentModel.DataAnnotations;


namespace Fall2025_Final_Humbuckers.Models.ViewModels
{
    public class ProfileViewModel
    {
        [Key]
        public string UserId { get; set; }
        public string? DisplayName { get; set; }
        public string Email { get; set; }
        public string? Bio { get; set; }
        public string? Location { get; set; }
        public byte[]? ProfilePic { get; set; }

        // For dropdown
        public List<string> CountryCodes { get; set; } = new List<string>();
    }
}

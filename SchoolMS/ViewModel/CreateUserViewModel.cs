using System.ComponentModel.DataAnnotations;

namespace SchoolMS.ViewModels
{
    public class CreateUserViewModel
    {
        [Required]
        public string Username { get; set; } = null!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;


        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;


        [Required]
        public string Role { get; set; } = null!;


        public int? StudentId { get; set; }


        public int? TeacherId { get; set; }


        public bool IsActive { get; set; } = true;
    }
}
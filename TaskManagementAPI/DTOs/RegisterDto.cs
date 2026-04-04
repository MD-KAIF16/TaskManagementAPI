using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs
{
    public class RegisterDto
    {

        //Request wali fields hh ye sb jo client se aayengi register karne ke liye
        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
        public string Username { get; set; } = string.Empty;


        [Required(ErrorMessage = "Email is required.")]
        [StringLength(100, ErrorMessage = "Email must be at most 100 characters.")]
        public string Email { get; set; } = string.Empty;



        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
        public string Password { get; set; } = string.Empty;
        
    }
}

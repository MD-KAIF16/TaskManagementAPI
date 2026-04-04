using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace TaskManagementAPI.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string Email { get; set; } = String.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public String Password { get; set; } = String.Empty;
    }
}

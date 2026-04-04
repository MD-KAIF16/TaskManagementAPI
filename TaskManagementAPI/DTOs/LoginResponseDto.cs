namespace TaskManagementAPI.DTOs
{
    public class LoginResponseDto
    {
        public string Login { get; set; } = String.Empty;


        public UserResponseDto User { get; set; } = null!;


        public DateTime ExpiresAt { get; set; }

    }
}

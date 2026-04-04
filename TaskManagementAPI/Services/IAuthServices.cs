using TaskManagementAPI.DTOs;

namespace TaskManagementAPI.Services
{
    public interface IAuthServices
    {
        Task<UserResponseDto> RegisterAsync(RegisterDto registerDto);    
        
        Task<LoginResponseDto> LoginAsync(LoginDto loginDto);       
    }
}

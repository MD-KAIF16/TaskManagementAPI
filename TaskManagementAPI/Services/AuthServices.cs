using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using TaskManagementAPI.Data;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Services
{
    public class AuthServices : IAuthServices
    {
        //This class will implement the IAuthServices interface and will contain the logic for user registration, login, and token generation. It will interact with the database to store user information and validate credentials during login.

        private readonly ApplicationDbContext _context; // This is the database context that will be used to interact with the database. It will be injected through the constructor.
        private readonly IConfiguration _configuration; // This is the configuration object that will be used to access application settings, such as the secret key for JWT token generation. It will also be injected through the constructor.
        private double expiresMinutes;

        public AuthServices(ApplicationDbContext context , IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<UserResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // check if a user already exists with the same username or email
            var existingUser = await _context.Users
                 .FirstOrDefaultAsync(u => u.Username == registerDto.Username || u.Email == registerDto.Email);

            if (existingUser != null)
            {
                throw new Exception("User with the same username or email already exists.");
            }


            //Hash the password before storing it in the database
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow

            };


            //Add the new user to the database and save changes
            _context.Users.Add(user); //in memory add
            await _context.SaveChangesAsync(); //save to database


            //Return  aresponse DTO with the user information (excluding the password hash)
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
        {
            //find user by email 
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            //check if user Exists
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }


            //verify the password using BCrypt
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash);

            if (!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            // Generate a JWT token for the authenticated user
            var token = GenerateJwtToken(user);

            var expiresInMinutes = double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!);
            var expiresAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

            return new LoginResponseDto
            {
                Login = token,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    Email = user.Email,
                    CreatedAt = user.CreatedAt
                },
                ExpiresAt = expiresAt
            };

            string GenerateJwtToken(User user)
            {
                // Get JWT secret key from configuration
                var secretKey = _configuration["JwtSettings:SecretKey"];
                var issuer = _configuration["JwtSettings:Issuer"];
                var audience = _configuration["JwtSettings:Audience"];
                var minutes = double.Parse(_configuration["JwtSettings:ExpiryMinutes"]!);

                // Validate configuration
                if (string.IsNullOrEmpty(secretKey))
                    throw new InvalidOperationException("JwtSettings:SecretKey is not configured. Check appsettings.json or environment variables.");

                // Create security key and signing credentials
                var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey));
                var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                // Create claims for the token (you can add more claims as needed)
                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                };

                // Create Token descriptor with user claims and token settings
                var jwt = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddMinutes(minutes),
                    signingCredentials: credentials
                );

                // return the generated token as a string
                return new JwtSecurityTokenHandler().WriteToken(jwt);
            }

    }

}




    
    }

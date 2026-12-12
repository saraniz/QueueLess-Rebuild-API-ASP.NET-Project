using QueueLess.DTOs;
using QueueLess.DTOs.Auth;
using QueueLess.Data;
using QueueLess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace QueueLess.Services
{
    public class AuthUser : IAuthService
    {
        private readonly AppDbContext _context; // EF Core database context — used to query and save users to the database
        private readonly IPasswordHasher<User> _passwordHasher; // ASP.NET Core Identity password hasher — used to hash and verify user passwords

        // Dependency injection constructor: receives services from the DI container
        // context — the AppDbContext instance registered in Program.cs
        // passwordHasher — the IPasswordHasher<User> instance registered in Program.cs
        public AuthUser(
            AppDbContext context,
            IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        private string GenerateJwtToken(User user)
        {
            // Placeholder JWT token — replace with real JWT generation when
            // Microsoft.IdentityModel.Tokens package is installed and configured.
            return $"placeholder-token-for-user-{user.Id}";
        }

        public async Task<UserRegisterResponseDTO> RegisterAsync(UserRegisterDTO dto)
        {
            // trim() remove the leading and trialling whitespaces
            // .ToLowerInvariant() — converts to lowercase using culture-invariant rules 
            var email = dto.Email.Trim().ToLowerInvariant();

            // _context.Users — the Users DbSet in your Entity Framework database context.
            // .AnyAsync(...) — asynchronously checks whether any row matches the condition; returns true/false.
            // _context	Accesses the database through Entity Framework Core.
            var existingUser = await _context.Users
                .AnyAsync(u => u.Email == email);

            if (existingUser)
            {
                throw new InvalidOperationException("Email already registered.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Role = UserRoles.Customer,
                IsActive = true
            };

            var passwordHash = _passwordHasher.HashPassword(
                user,
                dto.Password
            );

            user.SetPasswordHash(passwordHash);

            _context.Users.Add(user);

            return new UserRegisterResponseDTO
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            };
            
        }

        public async Task<LoginResponseDto> LoginAsync(LoginUserDto dto)
        {
            // 1. Find user
            var email = dto.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password."
                );
            }

            // 2. Check account status
            if (!user.IsActive)
            {
                throw new UnauthorizedAccessException(
                    "This account is inactive."
                );
            }

            // 3. Verify password
            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password."
                );
            }

            // 4. Generate JWT
            var token = GenerateJwtToken(user);

            // 5. Return response
            return new LoginResponseDto
            {
                Token = token,

                User = new UserRegisterResponseDTO
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt
                }
            };
            
        }

        public async Task<UserRegisterResponseDTO?> GetCurrentUserAsync(int userId)
        {
            // Not yet implemented — returns null placeholder
            return null;
        }
        
    }
    
}
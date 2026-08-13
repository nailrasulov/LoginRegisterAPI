using LoReg.Application.DTO_s;
using LoReg.Application.Interfaces;
using LoReg.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LoReg.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        public IdentityService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<PasswordCheckResult> CheckPasswordAsync(string username, string password)
        {
            var user = await _userManager.FindByNameAsync(username);
            if(user==null || !user.IsActive)
            {
                return new PasswordCheckResult { Status = PasswordCheckStatus.Failed};
            }

            var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

            if(result.IsLockedOut)
            {
                return new PasswordCheckResult { Status = PasswordCheckStatus.LockedOut };
            }

            if(!result.Succeeded)
            {
                return new PasswordCheckResult { Status = PasswordCheckStatus.Failed };
            }

            return new PasswordCheckResult { Status = PasswordCheckStatus.Success };

        }

        public async Task<CreateUserResult> CreateUserAsync(CreateUserRequest request)
        {
            var existing = await _userManager.FindByNameAsync(request.Username);
            if(existing is not null)
            {
                return new CreateUserResult
                {
                    Succeeded = false,
                    DuplicateUsername = true,
            
                };
            }

            var appUser = new AppUser
            {
                UserName = request.Username,
                FullName = request.FullName,
                DateOfBirth = request.DateOfBirth,
                Gender = Enum.Parse<Gender>(request.Gender),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(appUser, request.Password);

            if(!createResult.Succeeded)
            {
                return new CreateUserResult
                { 
                    Succeeded = false,
                    Errors = createResult.Errors.Select(e=>e.Description)
                };
            }

            await _userManager.AddToRoleAsync(appUser, request.Role);

            return new CreateUserResult
            {
                Succeeded = true,
                UserId = appUser.Id
            };
        }

        public async Task<UserResponseDto?> FindByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            
            if(user == null || !user.IsActive)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);

            return MapToDto(user, roles.FirstOrDefault() ?? string.Empty);
        }

        public async Task<UserResponseDto?> FindByUsernameAsync(string username)
        {
            var user = await _userManager.FindByNameAsync(username);

            if(user == null || !user.IsActive)
            {
                return null;
            }   

            var roles = await _userManager.GetRolesAsync(user);

            return MapToDto(user, roles.FirstOrDefault() ?? string.Empty);
        }

        private static UserResponseDto MapToDto(AppUser user, string role) => new()
        {
            Id = user.Id,
            FullName = user.FullName,
            Username = user.UserName!,
            DateOfBirth = user.DateOfBirth,
            Gender = user.Gender.ToString(),
            Role = role,
            CreatedAt = user.CreatedAt,
        };
    }
}

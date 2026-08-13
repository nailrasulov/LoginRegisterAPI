using LoReg.Application.DTO_s;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Application.Interfaces
{
    public interface IIdentityService
    {
        Task<CreateUserResult> CreateUserAsync(CreateUserRequest request);
        Task<PasswordCheckResult> CheckPasswordAsync(string username, string password);
        Task<UserResponseDto?> FindByUsernameAsync(string username);
        Task<UserResponseDto?> FindByIdAsync(int id);
    }

    public class CreateUserRequest
    {
        public string FullName { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public string Role { get; set; } = default!;
    }

    public class CreateUserResult
    {
        public bool Succeeded { get; set; }
        public int UserId { get; set; }
        public bool DuplicateUsername { get; set; }
        public IEnumerable<string> Errors { get; set; } = Array.Empty<string>();

    }

    public enum PasswordCheckStatus
    {
        Success,
        Failed,
        LockedOut
    }

    public class PasswordCheckResult
    {
        public PasswordCheckStatus Status { get; set; }
    }
}
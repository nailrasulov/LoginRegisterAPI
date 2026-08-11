using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoReg.Domain.Entities
{
    public class RefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; } = default!;
        public int UserId { get; set; }
        public DateTime ExpiresAt { get; set; } 
        public DateTime CreatedAt { get; set; }
        public bool IsRevoked { get; set; }

        public bool IsExpired => DateTime.UtcNow>=ExpiresAt;
        public bool IsActive => !IsRevoked && !IsExpired;

        public User User { get; set; } = default!;
    }
}

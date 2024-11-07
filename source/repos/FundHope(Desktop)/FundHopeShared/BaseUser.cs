using System;

namespace FundHopeShared.User
{
    public abstract class BaseUser
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }

        
        public abstract UserRole Role { get; }
    }
}

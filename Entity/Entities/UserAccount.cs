using System;

namespace Entity.Entities
{
    public class UserAccount
    {
        public int UserAccountId { get; set; }

        public string Username { get; set; }

        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }

        public string RoleName { get; set; }

        public bool IsActive { get; set; } = true;

    }
}

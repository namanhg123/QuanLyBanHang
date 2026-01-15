using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.DTOs
{
    public class LoginResultDto
    {
        public int UserAccountId { get; set; }
        public string Username { get; set; }
        public string RoleName { get; set; }
    }
}

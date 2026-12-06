using System;
using System.Collections.Generic;
using System.Text;

namespace Bll.DTOs
{
    public class LoginResponceDto
    {
        public string AccessToken { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public string RefreshToken { get; set; }
        public DateTime RefreshTokenExpiresAtUtc { get; set; }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models.Result
{
    public class RegistrationResult
    {
        public bool Success { get; set; }
        public string? UserId { get; set; }
        public string[] Errors { get; set; }
    }
}

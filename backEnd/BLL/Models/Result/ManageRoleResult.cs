using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Models.Result
{
    public class ManageRoleResult
    {
        public bool Success { get; set; }
        public string? UserId { get; set; }
        public string Error { get; set; } = string.Empty;
    }
}

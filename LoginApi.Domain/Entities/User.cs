using System;
using System.Collections.Generic;
using System.Text;

namespace LoginApi.Domain.Entities
{
    public class User : BaseAuditableEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}

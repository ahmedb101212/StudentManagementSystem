using Microsoft.AspNetCore.Identity;
using System;

namespace StudentManagementSystem.Models
{
    public class User : IdentityUser<int> // 🔑 Inherits IdentityUser with int Key
    {
        public string Role { get; set; }
        public DateTime? LastLogin { get; set; }
        public bool IsLocked { get; set; }
    }
}
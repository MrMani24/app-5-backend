using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app_5_backend.DTOs.Members
{
    public class MemberCreateDto
    {
        public required string Firstname { get; set; }
        public required string Lastname { get; set; }
        public string? ProfileImg { get; set; } 
        public required string Wealth { get; set; }
        public string? Title { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}
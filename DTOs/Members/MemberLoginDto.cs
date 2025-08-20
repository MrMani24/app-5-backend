using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app_5_backend.DTOs.Members
{
    public class MemberLoginDto
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
}
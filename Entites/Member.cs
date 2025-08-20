using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using app_5_backend.Entites.Base;

namespace app_5_backend.Entites
{
    public class Member : Thing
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
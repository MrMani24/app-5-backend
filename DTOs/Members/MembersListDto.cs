using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app_5_backend.DTOs.Members
{
    public class MembersListDto
    {
        public string? Id { get; set; }
        public required string Firstname { get; set; }
        public required string Lastname { get; set; }
        public string? ProfileImg { get; set; } = "person.webp";
        public required string Wealth { get; set; }
        public string? Title { get; set; }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app_5_backend.DTOs.Common
{
    public class CommonResultDto
    {
        public bool Successfull { get; set; }
        public string? Massage { get; set; }
    }
}
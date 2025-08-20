using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app_5_backend.Entites.Base
{
    public class Thing
    {
        public int Id { get; set; }
        public string Guid { get; set; } = System.Guid.NewGuid().ToString();
    }
}
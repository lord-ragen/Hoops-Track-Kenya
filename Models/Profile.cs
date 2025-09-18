using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoops_Track_Kenya.Models
{
    public class Profile
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; } // e.g., Player, Coach, Official
        public string Team { get; set; }
    }

}

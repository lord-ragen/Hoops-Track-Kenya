using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoops_Track_Kenya.Models
{
    public class Fixture
    {
        public int Id { get; set; }
        public string HomeTeam { get; set; }
        public string AwayTeam { get; set; }
        public string HomeLogoUrl { get; set; }
        public string AwayLogoUrl { get; set; }
        public DateTime GameTime { get; set; }
        public string Venue { get; set; }
    }

}

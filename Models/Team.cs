using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoops_Track_Kenya.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LogoUrl { get; set; }
        public string League { get; set; } // "Men" or "Women"
    }

    public class TeamGroup : List<Team>
    {
        public string LeagueName { get; set; }

        public TeamGroup(string leagueName, IEnumerable<Team> teams) : base(teams)
        {
            LeagueName = leagueName;
        }
    }
}


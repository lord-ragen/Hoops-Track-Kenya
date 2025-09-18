using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoops_Track_Kenya.Models
{
    
    
        public class Player
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Position { get; set; }
            public string TeamName { get; set; }
            public double PointsPerGame { get; set; }
            public double AssistsPerGame { get; set; }
            public double ReboundsPerGame { get; set; }
        }

  
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Race
    {
        public int RaceID { get; set; }
        public int RaceTrailsCount { get; set; }

        public ICollection<Track> Tracks { get; set; }
    }
}

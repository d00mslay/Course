using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Trail
    {
        public int TrailID { get; set; }
        public double TrailDistance { get; set; }
        public string TrailDifficulty { get; set; }

        public ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}

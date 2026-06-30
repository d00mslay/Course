using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Track
    {
        public int TrackID { get; set; }
        public int RaceID { get; set; }
        public int TrailID { get; set; }

        public Race Race { get; set; }
        public Trail Trail { get; set; }
        public ICollection<Competition> Competitions { get; set; }
    }
}

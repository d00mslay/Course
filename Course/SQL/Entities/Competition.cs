using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Competition
    {
        public Guid CompetitionID { get; set; }
        public int GroupID { get; set; }
        public int TrackID { get; set; }
        public DateTime CompetitionDate { get; set; }

        public Group Group { get; set; }
        public Track Track { get; set; }
        public ICollection<Result> Results { get; set; }
    }
}

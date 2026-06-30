using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Result
    {
        public int ParticipantID { get; set; }
        public Guid CompetitionID { get; set; }
        public TimeSpan TotalTime { get; set; }
        public int TotalPoints { get; set; }
        public bool PrizePlace { get; set; }

        public Participant Participant { get; set; }
        public Competition Competition { get; set; }
    }
}

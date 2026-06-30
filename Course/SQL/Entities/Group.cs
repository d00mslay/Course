using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQL.Entities;

namespace SQL.Entities
{
    internal class Group
    {
        public int GroupID { get; set; }
        public int? ParticipantID { get; set; }
        public int? MembershipID { get; set; }

        public Participant Participant { get; set; }
        public Membership Membership { get; set; }
        public ICollection<Competition> Competitions { get; set; } = new List<Competition>();
    }
}

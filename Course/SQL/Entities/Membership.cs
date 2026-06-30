using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Membership
    {
        public int MembershipID { get; set; }
        public int ParticipantsCount { get; set; }

        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}

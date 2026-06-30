using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SQL.Entities
{
    internal class Participant
    {
        public int ParticipantID { get; set; }
        public string FIO { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string EmailLower { get; set; }

        public ICollection<Group> Groups { get; set; } = new List<Group>();
        public ICollection<Result> Results { get; set; } = new List<Result>();
    }
}

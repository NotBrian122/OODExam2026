using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.TextFormatting;

namespace OODExam2026.Objects
{
     public class Member
    {
        public int MemberId { get; set; }
        public string FirstName { get; set; }
        public string Surname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ContactNumber { get; set; }
        public string MembershipType { get; set; }
        //one to many relationships
        public virtual List<TraningSession> TrainingSessions { get; set; }

        public Member()
        {
            TrainingSessions = new List<TraningSession>();
        }
        public override string ToString()
        {
            return $"{FirstName} {Surname} - {MembershipType}";
        }
    }
}

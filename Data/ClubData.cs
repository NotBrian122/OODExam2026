using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using OODExam2026.Objects;
using System.Security.Cryptography.X509Certificates;
namespace OODExam2026.Data
{
    public class ClubData:DbContext
    {
        public ClubData() : base("name=ClubData_Michael_2026") { }
        public DbSet<Member> Members { get; set; }
        public DbSet<TraningSession> TraningSessions { get; set; }

    }
}

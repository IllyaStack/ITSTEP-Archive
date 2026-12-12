using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class Doctors
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public decimal Premium { get; set; }
        public decimal Salary { get; set; }
        public string Surname { get; set; }

        public List<DoctorsExaminations> DoctorsExaminations { get; set; } = new();

    }
}

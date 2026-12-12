using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class Wards
    {
        public int Id { get; set; }

        public string Name { get; set; }
        public int Places { get; set; }

        public int DepartmentId { get; set; } 
        public Departments Department { get; set; }

        public List<DoctorsExaminations> DoctorsExaminations { get; set; } = new();
    }
}

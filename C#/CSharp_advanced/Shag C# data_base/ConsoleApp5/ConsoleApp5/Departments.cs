using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class Departments
    {
        public int Id { get; set; }
        
        public string Name { get; set; }
        public int Building {  get; set; }

        public List<Wards> Wards { get; set; } = new();

    }
}

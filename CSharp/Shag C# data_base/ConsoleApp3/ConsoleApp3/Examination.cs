using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    public class Examination
    {
        public int Id {  get; set; }

        public int DayOfWeek { get; set; }
        public TimeOnly EndTime { get; set; }
        public string Name { get; set; }
        public TimeOnly StartTime { get; set; }
    }
}

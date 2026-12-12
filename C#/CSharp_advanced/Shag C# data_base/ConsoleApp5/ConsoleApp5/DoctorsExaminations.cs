using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    public class DoctorsExaminations
    {
        public int Id { get; set; }

        public DateTime EndTime { get; set; }
        public DateTime StartTime { get; set; }

        public int WardsId {  get; set; }
        public Wards Wards { get; set; }

        public int DoctorsId { get; set; }
        public Doctors Doctors { get; set; }

        public int ExaminationsId { get; set; }
        public Examinations Examinations { get; set; }
    }
}
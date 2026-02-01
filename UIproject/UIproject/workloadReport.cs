using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UIproject
{
    public class workloadReport
    {
        public int schedule_id { get; set; }
        public int faculty_course_id { get; set; }
        public string faculty_name { get; set; }
        public string course_name { get; set; }
        public string room_name { get; set; }
        public string day_of_week { get; set; }
        public string start_time { get; set; }
        public string end_time { get; set; }
    }
}

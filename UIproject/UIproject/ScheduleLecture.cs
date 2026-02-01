using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class ScheduleLecture
    {
        public int faculty_id {  get; set; }
        public int schedule_id { get; set; }
        public int faculty_course_id {  get; set; }
        public int room_id {  get; set; }
        public  string weekday { get; set; }
        public string start_time {  get; set; }
        public string end_time { get; set; }
        public ScheduleLecture(int  schedule_id, int faculty_course_id,string weekday,string start_time,string end_time)
        {
            this.schedule_id = schedule_id;
            this.faculty_course_id = faculty_course_id;
            this.weekday = weekday;
            this.start_time = start_time;
            this.end_time= end_time;
        }
        public ScheduleLecture(int faculty_course_id, string weekday, string start_time,string end_time)
        {
            this.faculty_course_id = faculty_course_id;
            this.weekday = weekday;
            this.start_time = start_time;
            this.end_time = end_time;
        }
        public ScheduleLecture(int schedule_id)
        {
            this.schedule_id = schedule_id;
        }
        public void Insert()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_course_schedule WHERE faculty_course_id = {faculty_course_id} AND room_id={room_id} AND day_of_week='{weekday}' AND start_time='{start_time}' BETWEEN start_time AND end_time";
            var reader = DatabaseHelper.Instance.getData(q2);
            if (reader.Read())
            {
                int count = reader.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Schedule is Already Allocated");
                    return;
                }
            }
            string q4 = $"select f.faculty_id from faculty_course_schedule fc inner join faculty_courses f on fc.faculty_course_id=f.faculty_course_id inner join faculty u on u.faculty_id=f.faculty_id where fc.faculty_course_id={faculty_course_id}";
            var reader3 = DatabaseHelper.Instance.getData(q4);
            if (reader3.Read())
            {
                faculty_id = reader3.GetInt32(0);
                string q3 = $"select fr.room_id from faculty_room_allocations fr inner join faculty_courses c on c.faculty_id=fr.faculty_id inner join faculty_course_schedule fc on fc.faculty_course_id=c.faculty_course_id where fr.faculty_id={faculty_id}";
                var reader2 = DatabaseHelper.Instance.getData(q3);
                if (reader2.Read())
                {
                    room_id = reader2.GetInt32(0);

                    string query = $"INSERT INTO faculty_course_schedule (faculty_course_id, room_id,day_of_week,start_time,end_time) VALUES ({faculty_course_id}, {room_id},'{weekday}','{start_time}',end_time='{end_time}')";
                    var reader1 = DatabaseHelper.Instance.Update(query);
                    if (reader1 > 0)
                    {
                        MessageBox.Show("Values Inserted Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Try Again");
                    }
                }
            }

        }
        public void Update()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_course_schedule WHERE faculty_course_id = {faculty_course_id} AND room_id={room_id} AND day_of_week='{weekday}' AND '{start_time}' BETWEEN start_time AND end_time";
            var reader = DatabaseHelper.Instance.getData(q2);
            if (reader.Read())
            {
                int count = reader.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Schedule is Already Allocated");
                    return;
                }
            }
            string q4 = $"select f.faculty_id from faculty_course_schedule fc inner join faculty_courses f on fc.faculty_course_id=f.faculty_course_id inner join faculty u on u.faculty_id=f.faculty_id where fc.faculty_course_id={faculty_course_id}";
            var reader3 = DatabaseHelper.Instance.getData(q4);
            if (reader3.Read())
            {
                faculty_id = reader3.GetInt32(0);
                string q3 = $"select fr.room_id from faculty_room_allocations fr inner join faculty_courses c on c.faculty_id=fr.faculty_id inner join faculty_course_schedule fc on fc.faculty_course_id=c.faculty_course_id where fr.faculty_id={faculty_id}";
                var reader2 = DatabaseHelper.Instance.getData(q3);
                if (reader2.Read())
                {
                    room_id = reader2.GetInt32(0);

                    string query = $"UPDATE faculty_course_schedule SET room_id={room_id},day_of_week='{weekday}',start_time='{start_time}',end_time='{end_time}' WHERE schedule_id = {schedule_id}";
                    var reader1 = DatabaseHelper.Instance.Update(query);
                    if (reader1 > 0)
                    {
                        MessageBox.Show("Values Updated Successfully");
                    }
                    else
                    {
                        MessageBox.Show("Try Again");
                    }
                }
            }

        }
        public void Delete()
        {
            string query = $"DELETE FROM faculty_course_schedule WHERE schedule_id={schedule_id}";
            var reader = DatabaseHelper.Instance.Update(query);
            if (reader > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public static string View()
        {
            string q = $"select fs.schedule_id,fs.faculty_course_id,f.name,c.course_name,fs.room_id,r.room_name,fs.day_of_week,fs.start_time,fs.end_time from faculty_course_schedule fs inner join faculty_courses fc on fs.faculty_course_id=fc.faculty_course_id inner join rooms r on r.room_id=fs.room_id inner join courses c on c.course_id=fc.course_id inner join semesters s on s.semester_id=fc.semester_id inner join faculty f on fc.faculty_id=f.faculty_id";
            return q;
        }
    }
}

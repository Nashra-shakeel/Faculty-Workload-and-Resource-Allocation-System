using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class courseAllocation
    {
        public string faculty_name { get; set; }
        public int faculty_id { get; set; }
        public int faculty_course_id {  get; set; }
        public string course_name { get; set; }
        public int course_id { get; set; }
        public string term { get; set; }
        public int year { get; set; }
        public int semester_id { get; set; }
        public courseAllocation(int faculty_id,int course_id,int semester_id)
        {
            this.faculty_id = faculty_id;
            this.course_id = course_id;
            this.semester_id = semester_id;
        }
        public courseAllocation(int faculty_course_id)
        {
            this.faculty_course_id = faculty_course_id;
        }
        public courseAllocation(int faculty_course_id,int faculty_id,int course_id,int semester_id)
        {
            this.faculty_course_id=faculty_course_id;
            this.faculty_id=faculty_id;
            this.course_id = course_id;
            this.semester_id = semester_id;
        }
        public void Update()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_courses WHERE faculty_id = {faculty_id} AND course_id={course_id} AND semester_id={semester_id}";
            var reader = DatabaseHelper.Instance.getData(q2);
            if (reader.Read())
            {
                int count = reader.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Course is Already Allocated");
                    return;
                }
            }
            string query = $"UPDATE faculty_course_schedule SET faculty_course_id = {faculty_course_id} WHERE faculty_course_id={faculty_course_id}";
            var reader2 = DatabaseHelper.Instance.Update(query);
            string query1 = $"UPDATE faculty_courses SET faculty_id = {faculty_id},course_id={course_id},semester_id={semester_id} WHERE faculty_course_id={faculty_course_id}";
            var reader1 = DatabaseHelper.Instance.Update(query1);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Updated Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Insert()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_courses WHERE faculty_id = {faculty_id} AND course_id={course_id} AND semester_id={semester_id}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Course is Already Allocated");
                    return;
                }
            }
            string query = $"INSERT INTO faculty_courses (faculty_id, course_id, semester_id) VALUES ({faculty_id}, {course_id}, {semester_id});";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Values Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Delete()
        {
            string query1 = $"DELETE FROM faculty_course_schedule WHERE faculty_course_id = {faculty_course_id}";
            var reader = DatabaseHelper.Instance.Update(query1);
            string query = $"DELETE FROM faculty_courses WHERE faculty_course_id={faculty_course_id}";
            var reader1 = DatabaseHelper.Instance.Update(query);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
        }
        public static string View()
        {
            string q = $"select c.faculty_course_id,f.name,co.course_name,concat(s.term,\" \",s.year) as semester\r\nfrom faculty_courses c inner join faculty f on c.faculty_id=f.faculty_id inner join courses co\r\non co.course_id=c.course_id inner join semesters s on s.semester_id=c.semester_id";
            return q;
        }
    }
}

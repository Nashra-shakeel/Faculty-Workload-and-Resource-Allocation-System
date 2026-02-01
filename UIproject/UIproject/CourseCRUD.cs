using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Windows.Forms;

namespace UIproject
{
    public class CourseCRUD
    {
        public int course_id { get; set; }
        public string course_name { get; set; }
        public string course_type { get; set; }
        public int contact_hour { get; set; }
        public int credit_hour { get; set; }
        public CourseCRUD(string course_name, string course_type, int contact_hour, int credit_hour)
        {
            this.course_name = course_name;
            this.course_type = course_type;
            this.contact_hour = contact_hour;
            this.credit_hour = credit_hour;
        }
        public CourseCRUD(int course_id, string course_name, string course_type, int contact_hour, int credit_hour)
        {
            this.course_id = course_id;
            this.course_name = course_name;
            this.course_type = course_type;
            this.contact_hour = contact_hour;
            this.credit_hour = credit_hour;
        }
        public CourseCRUD(int course_id)
        {
            this.course_id = course_id;
        }
        public void Insert()
        {
            string q2 = $"SELECT COUNT(*) FROM courses WHERE course_name='{course_name}' AND course_type='{course_type}' AND credit_hours={credit_hour} AND contact_hours={contact_hour}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Course is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO courses (course_name,course_type,credit_hours,contact_hours) VALUES ('{course_name}','{course_type}',{credit_hour},{contact_hour});";
            var reader1 = DatabaseHelper.Instance.Update(query1);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Update()
        {
            string q2 = $"SELECT COUNT(*) FROM courses WHERE course_name='{course_name}' AND course_type='{course_type}' AND credit_hours={credit_hour} AND contact_hours={contact_hour}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Course is Already Added");
                    return;
                }
            }
            string query = $"UPDATE courses SET course_name='{course_name}',course_type='{course_type}',credit_hours={credit_hour},contact_hours={contact_hour} WHERE course_id={course_id}";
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
        public void Delete()
        {
            string query = $"DELETE FROM courses WHERE course_id={course_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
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
            string query = $"SELECT * FROM courses";
            return query;
        }
    }
}

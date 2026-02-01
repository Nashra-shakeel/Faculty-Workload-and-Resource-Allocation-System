using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Windows.Forms;

namespace UIproject
{
    public class FacultyCRUD
    {
        public int faculty_id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public int phoneN { get; set; }
        public string designation { get; set; }
        public int designation_id {  get; set; }
        public string reaserch_area { get; set; }
        public int teaching_hours { get; set; }
        public int user_id { get; set; }
        public FacultyCRUD(string name, string email, int phoneN, string DID, string reasearch, int teachingH)
        {
            this.name = name;
            this.email = email;
            this.phoneN = phoneN;
            designation = DID;
            reaserch_area = reasearch;
            teaching_hours = teachingH;
        }
        public FacultyCRUD(int faculty_id, string name, string email, int phoneN, string designation, string reaserch_area, int teaching_hours)
        {
            this.faculty_id = faculty_id;
            this.name = name;
            this.email = email;
            this.phoneN = phoneN;
            this.designation = designation;
            this.reaserch_area = reaserch_area;
            this.teaching_hours = teaching_hours;
        }
        public FacultyCRUD(int faculty_id)
        {
            this.faculty_id = faculty_id;
        }
        public void Insert()
        {
            string query = $"SELECT u.user_id from users u natural join faculty f where u.email='{email}' ";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                user_id = reader.GetInt32(0);
            }
            string q2 = $"SELECT COUNT(*) FROM faculty WHERE  name='{name}' AND email='{email}' AND contact={phoneN} AND designation_id={designation_id} AND research_area='{reaserch_area}' AND total_teaching_hours='{teaching_hours}' AND user_id={user_id}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Faculty is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO faculty (name,email,contact,designation_id,research_area,total_teaching_hours,user_id) VALUES ('{name}','{email}',{phoneN},{designation_id},'{reaserch_area}',{teaching_hours},{user_id});";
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
            string query = $"SELECT u.user_id from users u natural join faculty f on u.email='{email}' ";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                user_id = reader.GetInt32(0);
            }
            string q2 = $"SELECT COUNT(*) FROM faculty WHERE  name='{name}' AND email='{email}' AND contact={phoneN} AND designation_id={designation_id} AND research_area='{reaserch_area}' AND total_teaching_hours='{teaching_hours}' AND user_id={user_id}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Faculty is Already Added");
                    return;
                }
            }
            string query1 = $"UPDATE faculty SET name='{name}',email='{email}',contact={phoneN},designation_id={designation_id},research_area='{reaserch_area}',total_teaching_hours='{teaching_hours}',user_id={user_id} WHERE faculty_id={faculty_id}";
            var reader1 = DatabaseHelper.Instance.Update(query1);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Updated Successfully");
                string query2 = $"UPDATE users SET username='{name}',email='{email}' WHERE user_id={user_id}";
                var reader3 = DatabaseHelper.Instance.Update(query);
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Delete()
        {
            string query1 = $"DELETE FROM users WHERE email = (SELECT email FROM faculty WHERE faculty_id = {faculty_id})";
            int userDeleted = DatabaseHelper.Instance.Update(query1);
            string[] tables = { "faculty_admin_roles", "faculty_course_schedule", "faculty_courses", "faculty_projects", "faculty_requests", "faculty_room_allocations" };
            foreach (var table in tables)
            {
                string query2 = $"DELETE FROM {table} WHERE faculty_id = {faculty_id}";
                DatabaseHelper.Instance.Update(query2);
            }
            string query = $"DELETE FROM faculty WHERE faculty_id={faculty_id}";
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
            string query = $"SELECT * FROM faculty";
            return query;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UIproject
{
    public class AdministrativeDuties
    {
        public string facultyName { get; set; }
        public int facultyID { get; set; }
        public string role { get; set; }
        public string term { get; set; }
        public int year { get; set; }
        public int semesterid {  get; set; }
        public string Role_name {  get; set; }
        public int admin_role_id {  get; set; }
        public AdministrativeDuties(int faculty_id,int semester_id,string role_name)
        {
            this.facultyID = faculty_id;
            this.semesterid = semester_id;
            this.role = role_name;
        }
        public AdministrativeDuties(int admin_role_id,int faculty_id,int semester_id,string role_name)
        {
            this.admin_role_id= admin_role_id;
            this.facultyID= faculty_id;
            this.semesterid= semester_id;
            this.role = role_name;
        }
        public AdministrativeDuties(int admin_role_id)
        {
            this.admin_role_id = admin_role_id;
        }

        public void Insert()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_admin_roles WHERE faculty_id = {facultyID} AND role_name='{role}' AND semester_id={semesterid}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Role is Already Allocated");
                    return;
                }
            }
            string query = $"INSERT INTO faculty_admin_roles (faculty_id, role_name, semester_id) VALUES ({facultyID}, '{role}', {semesterid})";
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
        public void update()
        {
            string q2 = $"SELECT COUNT(*) FROM faculty_admin_roles WHERE faculty_id = {facultyID} AND role_name='{role}' AND semester_id={semesterid}";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Role is Already Allocated");
                    return;
                }
            }
            string query = $"UPDATE faculty_admin_roles SET faculty_id = {facultyID},role_name='{role}',semester_id={semesterid} WHERE admin_role_id={admin_role_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Updated Successfully");
            }
        }
        public void Delete()
        {
            string query = $"DELETE FROM faculty_admin_roles WHERE admin_role_id={admin_role_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
        }
        public static string View()
        {
            string q=$"Select fr.admin_role_id,fr.faculty_id,fr.role_name,f.name,fr.semester_id,concat(s.term,\" \",s.year) as semester from faculty_admin_roles fr inner join faculty f on f.faculty_id=fr.faculty_id inner join semesters s on s.semester_id=fr.semester_id";
            return q;
        }
    }
}

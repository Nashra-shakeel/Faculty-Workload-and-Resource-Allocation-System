using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class ResearchSuperv
    {
        public int faculty_project_id {  get; set; } 
        public string faculty_name { get; set; }
        public string project_title { get; set; }
        public int supervision_hours { get; set; }
        public int faculty_id { get; set; }
        public int project_id { get; set; }
        public int semester_id { get; set; }
        public int year {  get; set; }
        public string term {  get; set; }
        public ResearchSuperv(int faculty_id,int project_id,int semester_id,int supervisionHours)
        {
            this.faculty_id = faculty_id;
            this.project_id = project_id;
            this.semester_id = semester_id;
            supervision_hours=supervisionHours;
        }
        public ResearchSuperv(int faculty_project_id,int faculty_id, int project_id, int semester_id, int supervisionHours)
        {
            this.faculty_project_id = faculty_project_id;
            this.faculty_id = faculty_id;
            this.project_id = project_id;
            this.semester_id = semester_id;
            supervision_hours = supervisionHours;
        }
        public ResearchSuperv(int faculty_project_id)
        {
            this.faculty_project_id=faculty_project_id;
        }

        public void Update()
        {
            string q = $"SELECT COUNT(*) FROM faculty_projects WHERE faculty_id = {faculty_id} AND project_id={project_id} AND semester_id={semester_id} AND supervision_hours={supervision_hours}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Project is Already Allocated");
                    return;
                }
            }
            if (supervision_hours >= 10)
            {
                MessageBox.Show("Supervision Hours can only be less than or equal to 10. Enter Again");
                return;
            }
            string query = $"UPDATE faculty_projects SET faculty_id = {faculty_id},project_id={project_id},semester_id={semester_id},supervision_hours={supervision_hours} WHERE faculty_project_id={faculty_project_id}";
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
            string query = $"DELETE FROM faculty_projects WHERE faculty_project_id={faculty_project_id}";
            var reader1 = DatabaseHelper.Instance.Update(query);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Insert()
        {
            string q = $"SELECT COUNT(*) FROM faculty_projects WHERE faculty_id = {faculty_id} AND project_id={project_id} AND semester_id={semester_id} AND supervision_hours={supervision_hours}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Project is Already Allocated");
                    return;
                }
            }
            if (supervision_hours>=10)
            {
                MessageBox.Show("Supervision Hours can only be less than or equal to 10. Enter Again");
                return;
            }
            string query = $"INSERT INTO faculty_projects (faculty_id, project_id, semester_id, supervision_hours) VALUES ({faculty_id}, {project_id}, {semester_id}, {supervision_hours})";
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
        public static string View()
        {
            string q=$"select fp.faculty_project_id,fp.faculty_id,f.name,p.title,fp.semester_id,concat(s.term,\" \",s.year) as semester,fp.supervision_hours from faculty_projects fp inner join faculty f on fp.faculty_id=f.faculty_id inner join projects p on p.project_id=fp.project_id inner join semesters s on s.semester_id=fp.semester_id";
            return q;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;

namespace UIproject
{
    public class ProjectCRUD
    {
        public int project_id {  get; set; }
        public string title {  get; set; }
        public string description { get; set; }
        public ProjectCRUD(int project_id, string title, string description)
        {
            this.project_id = project_id;
            this.title = title;
            this.description = description;
        }
        public ProjectCRUD(String title,string description)
        {
            this.title = title;
            this.description = description;
        }
        public ProjectCRUD(int project_id)
        {
            this.project_id = project_id;

        }
        public void Insert()
        {
            string q2 = $"SELECT COUNT(*) FROM projects WHERE  title='{title}' AND description='{description}'";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Project is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO projects (title,description) VALUES ('{title}','{description}')";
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
        public void Delete()
        {
            string query = $"DELETE FROM projects WHERE project_id={project_id}";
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
        public void Update()
        {
            string q2 = $"SELECT COUNT(*) FROM projects WHERE  title='{title}' AND description='{description}'";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Project is Already Added");
                    return;
                }
            }
            string query = $"UPDATE projects SET title='{title}',description='{description}' WHERE project_id={project_id}";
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
        public static string View()
        {
            string query=$"SELECT * FROM projects";
            return query;
        }
    }
}

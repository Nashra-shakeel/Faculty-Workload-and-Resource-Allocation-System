using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace UIproject
{
    public partial class AddcourseAllocation : Form
    {
       
        public AddcourseAllocation()
        {
            InitializeComponent();
            FacultyName();
            CourseName();
            TermYear();
        }

        private void FacultyName()
        {
            string query = $"SELECT faculty_id,name FROM faculty";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["faculty_id"].ToString() + " " + reader["name"].ToString()); ;
            }
        }

        private void CourseName()
        {
            string query = $"SELECT course_id,course_name FROM courses";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox2.Items.Add(reader["course_id"].ToString() + " " + reader["course_name"].ToString());
            }
        }

        private void TermYear()
        {
            string query = $"SELECT semester_id,term,year FROM semesters";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox3.Items.Add(reader["semester_id"].ToString() + " " + reader["term"].ToString() + " " + reader["year"].ToString());
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public courseAllocation Input()
        {
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string course = comboBox2.SelectedItem.ToString();
            string[] split2 = course.Split(' ');
            int CID = int.Parse(split2[0]);
            string semester = comboBox3.SelectedItem.ToString();
            string[] split3 = semester.Split(' ');
            int SID = int.Parse(split3[0]);
            return new courseAllocation(FID, CID, SID);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox2.Text) || string.IsNullOrEmpty(comboBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            courseAllocation C = Input();
            C.Insert();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODworkload h = new HODworkload();
            h.ShowDialog();
        }

        private void AddcourseAllocation_Load(object sender, EventArgs e)
        {

        }
    }
}

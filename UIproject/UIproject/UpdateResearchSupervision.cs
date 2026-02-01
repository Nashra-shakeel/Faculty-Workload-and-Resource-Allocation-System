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

namespace UIproject
{
    public partial class UpdateResearchSupervision : Form
    {
        public UpdateResearchSupervision()
        {
            InitializeComponent();
            FacultyName();
            ProjectTitle();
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
        private void ProjectTitle()
        {
            string query = $"SELECT project_id,title FROM projects";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox2.Items.Add(reader["project_id"].ToString() + " " + reader["title"].ToString());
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

        public ResearchSuperv Input()
        {
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string Project = comboBox2.SelectedItem.ToString();
            string[] split2 = Project.Split(' ');
            int PID = int.Parse(split2[0]);
            string semester = comboBox3.SelectedItem.ToString();
            string[] split3 = semester.Split(' ');
            int SID = int.Parse(split3[0]);
            int Shour = int.Parse(textBox3.Text);
            int facultyPID = int.Parse(textBox1.Text);
            return new ResearchSuperv(facultyPID,FID, PID, SID, Shour);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewResearchSupervision form= new ViewResearchSupervision();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(comboBox2.Text) || string.IsNullOrEmpty(comboBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ResearchSuperv U = Input();
            U.Update();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ResearchSupervisionCRUDform form= new ResearchSupervisionCRUDform();
            form.ShowDialog();
        }

        private void UpdateResearchSupervision_Load(object sender, EventArgs e)
        {

        }
    }
}

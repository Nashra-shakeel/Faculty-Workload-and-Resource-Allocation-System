using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Google.Protobuf;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UIproject
{
    public partial class UpdateCourseAllocation : Form
    {
        public UpdateCourseAllocation()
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
        public courseAllocation Input()
        {
            int FCID = int.Parse(textBox1.Text);
            string faculty=comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string course=comboBox2.SelectedItem.ToString();
            string[] split2= course.Split(' ');
            int CID=int.Parse(split2[0]);
            string semester= comboBox3.SelectedItem.ToString();
            string[] split3= semester.Split(' ');
            int SID=int.Parse(split3[0]);
            return new courseAllocation(FCID,FID,CID,SID);

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            courseAllocationCRUDform courseAllocationCRUDform = new courseAllocationCRUDform();
            courseAllocationCRUDform.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewCourseAllocation courseAllocation = new ViewCourseAllocation();
            courseAllocation.ShowDialog();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox2.Text) || string.IsNullOrEmpty(comboBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            courseAllocation U = Input();
            U.Update();
        }
        private void UpdateCourseAllocation_Load(object sender, EventArgs e)
        {

        }
    }
}

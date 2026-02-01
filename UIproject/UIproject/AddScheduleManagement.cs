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
    public partial class ScheduleForm : Form
    {
        public ScheduleForm()
        {
            InitializeComponent();
            faculty_course();
         }
        public void faculty_course()
        {
            string query = $"SELECT distinct fc.faculty_course_id,f.name,c.course_name FROM faculty_courses fc inner join faculty_room_allocations fr on fc.faculty_id=fr.faculty_id inner join courses c on c.course_id=fc.course_id inner join faculty f on f.faculty_id=fc.faculty_id";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["faculty_course_id"].ToString()+" "+ reader["name"].ToString()+" " + reader["course_name"].ToString());

            }
        }
        public ScheduleLecture Input()
        {
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split= faculty.Split(' ');
            int fcid = int.Parse(split[0]);
            string day = comboBox3.SelectedItem.ToString();
            string startTime = textBox3.Text.Trim();
            string end=textBox1.Text.Trim();
            return new ScheduleLecture(fcid, day, startTime,end);
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
      

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox3.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ScheduleLecture S = Input();
            S.Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ScheduleMangementCRUDform form=new ScheduleMangementCRUDform();
            form.ShowDialog();
        }

        private void textBox3_Enter_1(object sender, EventArgs e)
        {
            if (textBox3.Text == "HH:MM:SS")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "HH:MM:SS")
            {
                textBox1.Text = "";
                textBox1.ForeColor = Color.Black;
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void ScheduleForm_Load(object sender, EventArgs e)
        {

        }
    }
}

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
    public partial class UpdateScheduleManagement : Form
    {
        public UpdateScheduleManagement()
        {
            InitializeComponent();
            faculty_course();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        public void faculty_course()
        {
            string query = $"SELECT distinct fc.faculty_course_id,f.name,c.course_name FROM faculty_courses fc inner join faculty_room_allocations fr on fc.faculty_id=fr.faculty_id inner join courses c on c.course_id=fc.course_id inner join faculty f on f.faculty_id=fc.faculty_id\r\n";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["faculty_course_id"].ToString());

            }
        }
        public ScheduleLecture Input()
        {
            int sid = int.Parse(textBox1.Text);
            int fcid = int.Parse(comboBox1.SelectedItem.ToString());
            string day = comboBox3.SelectedItem.ToString();
            string startTime = textBox3.Text.Trim();
            string end=textBox2.Text.Trim();
            return new ScheduleLecture(sid,fcid,day,startTime, end);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox3.Text) ||string.IsNullOrEmpty(comboBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ScheduleLecture U = Input();
            U.Update();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ScheduleMangementCRUDform form=new ScheduleMangementCRUDform();
            form.ShowDialog();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "HH:MM:SS")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewScheduleManagement view= new ViewScheduleManagement();
            view.ShowDialog();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_Enter(object sender, EventArgs e)
        {
            if (textBox2.Text == "HH:MM:SS")
            {
                textBox2.Text = "";
                textBox2.ForeColor = Color.Black;
            }
        }

        private void UpdateScheduleManagement_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

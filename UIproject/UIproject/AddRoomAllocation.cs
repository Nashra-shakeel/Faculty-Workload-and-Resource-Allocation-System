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
    public partial class AddRoomAllocation : Form
    {
        public AddRoomAllocation()
        {
            InitializeComponent();
            FacultyName();
            RoomTitle();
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
        private void RoomTitle()
        {
            string query = $"SELECT room_id,room_name FROM rooms";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox2.Items.Add(reader["room_id"].ToString() + " " + reader["room_name"].ToString());
            }
        }
        public RoomAllocation Input()
        {
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string room = comboBox2.SelectedItem.ToString();
            string[] split2 = room.Split(' ');
            int RID = int.Parse(split2[0]);
            string semester = comboBox3.SelectedItem.ToString();
            string[] split3 = semester.Split(' ');
            int SID = int.Parse(split3[0]);
            int Rhour = int.Parse(textBox1.Text);
            return new RoomAllocation(FID, RID, Rhour, SID);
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
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox2.Text) || string.IsNullOrEmpty(comboBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            RoomAllocation I = Input();
            I.Insert();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomAllocationCRUDform form= new RoomAllocationCRUDform();
            form.ShowDialog();
        }



    }
}

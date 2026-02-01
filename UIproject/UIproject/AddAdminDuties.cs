using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Org.BouncyCastle.Tls.Crypto;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UIproject
{
    public partial class AddAdminDuties : Form
    {
        public AddAdminDuties()
        {
            InitializeComponent();
            FacultyName();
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
        private void TermYear()
        {
            string query = $"SELECT semester_id,term,year FROM semesters";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox2.Items.Add(reader["semester_id"].ToString() + " " + reader["term"].ToString() + " " + reader["year"].ToString());
            }
        }
        public AdministrativeDuties Input()
        {
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string semester = comboBox2.SelectedItem.ToString();
            string[] split3 = semester.Split(' ');
            int SID = int.Parse(split3[0]);
            string role = textBox1.Text;
            return new AdministrativeDuties(FID, SID, role);
        }

        private void AddAdminDuties_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(comboBox2.SelectedItem.ToString()) || string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }

            AdministrativeDuties I = Input();
            I.Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdministrativeDutiesCRUDForm hod=new AdministrativeDutiesCRUDForm();
            hod.ShowDialog();

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

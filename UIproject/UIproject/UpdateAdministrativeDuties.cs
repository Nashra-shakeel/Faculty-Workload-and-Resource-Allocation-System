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
    public partial class UpdateAdministrativeDuties : Form
    {
        public UpdateAdministrativeDuties()
        {
            InitializeComponent();
            FacultyName();
            TermYear();
        }

        private void UpdateAdministrativeDuties_Load(object sender, EventArgs e)
        {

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
            int id = int.Parse(textBox2.Text);
            string faculty = comboBox1.SelectedItem.ToString();
            string[] split = faculty.Split(' ');
            int FID = int.Parse(split[0]);
            string semester = comboBox2.SelectedItem.ToString();
            string[] split3 = semester.Split(' ');
            int SID = int.Parse(split3[0]);
            string role = textBox1.Text;
            return new AdministrativeDuties(id,FID, SID, role);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            AdministrativeDuties U = Input();
            U.update();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ViewAdministrativeDuties view=new ViewAdministrativeDuties();
            view.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdministrativeDutiesCRUDForm form = new AdministrativeDutiesCRUDForm();
            form.ShowDialog();
        }
    }
}

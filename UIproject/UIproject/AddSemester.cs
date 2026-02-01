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
    public partial class AddSemester : Form
    {
        public AddSemester()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        public SemesterCRUD Input()
        {
            string term=comboBox1.Text;
            int year = int.Parse(textBox3.Text);
            return new SemesterCRUD(term, year);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            SemesterCRUD E= Input();
            E.Insert();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            SemesterCRUDform semesterCRUDform = new SemesterCRUDform();
            semesterCRUDform.ShowDialog();
        }

        private void AddSemester_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

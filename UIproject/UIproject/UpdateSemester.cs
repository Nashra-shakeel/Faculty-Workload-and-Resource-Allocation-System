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
    public partial class UpdateSemester : Form
    {
        public UpdateSemester()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        public SemesterCRUD Input()
        {
            int ID = int.Parse(textBox1.Text);
            string term = comboBox1.Text;
            int year = int.Parse(textBox3.Text);
            return new SemesterCRUD(ID, term, year);
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            SemesterCRUDform form = new SemesterCRUDform();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)|| string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            SemesterCRUD U = Input();
            U.Update();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewSemester view= new ViewSemester();
            view.ShowDialog();
        }

        private void UpdateSemester_Load(object sender, EventArgs e)
        {

        }
    }
}

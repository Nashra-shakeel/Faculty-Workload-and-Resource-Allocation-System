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
    public partial class AddCourse : Form
    {
        public AddCourse()
        {
            InitializeComponent();
        }

        private void AddCourse_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            CourseCRUD C = Input();
            C.Insert();
        }
        public CourseCRUD Input()
        {
            string name = textBox1.Text;
            string type = textBox2.Text;
            int creditH = int.Parse(textBox4.Text);
            int contactH = int.Parse(textBox3.Text);
            return new CourseCRUD(name,type,contactH,creditH);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseCRUDform courseCRUDform = new CourseCRUDform();
            courseCRUDform.ShowDialog();
        }
    }
}

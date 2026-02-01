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
    public partial class AddProject : Form
    {
        public AddProject()
        {
            InitializeComponent();
        }

        private void AddProject_Load(object sender, EventArgs e)
        {

        }
        public ProjectCRUD Input()
        {
            string title = textBox1.Text;
            string description = textBox3.Text;
            return new ProjectCRUD(title,description);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProjectCRUDform form= new ProjectCRUDform();
            form.ShowDialog();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ProjectCRUD I = Input();
            I.Insert();
        }
    }
}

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
    public partial class UpdateProject : Form
    {
        public UpdateProject()
        {
            InitializeComponent();
        }

        private void UpdateProject_Load(object sender, EventArgs e)
        {

        }
        public ProjectCRUD Input()
        {
            int ID = int.Parse(textBox1.Text);
            string title=textBox3.Text;
            string description=textBox4.Text;
            return new ProjectCRUD(ID, title, description);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProjectCRUDform projectCRUDform = new ProjectCRUDform();
            projectCRUDform.ShowDialog();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ProjectCRUD U = Input();
            U.Update();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewProject view=new ViewProject();
            view.ShowDialog();
        }
    }
}

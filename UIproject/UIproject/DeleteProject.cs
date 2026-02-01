using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public partial class DeleteProject : Form
    {
        public DeleteProject()
        {
            InitializeComponent();
            Data();
        }

        private void DeleteProject_Load(object sender, EventArgs e)
        {

        }
        public void Data()
        {
            string query = ProjectCRUD.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }
        public ProjectCRUD Input()
        {
            int ID = int.Parse(textBox1.Text);
            return new ProjectCRUD(ID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            ProjectCRUD D = Input();
            D.Delete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProjectCRUDform form = new ProjectCRUDform();
            form.ShowDialog();
        }
    }
}

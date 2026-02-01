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
    public partial class DeleteCourse : Form
    {
        public DeleteCourse()
        {
            InitializeComponent();
            Data();
        }

        private void DeleteCourse_Load(object sender, EventArgs e)
        {

        }
        public void Data()
        {
            string query = CourseCRUD.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }
        public CourseCRUD Input()
        {
            int ID=int.Parse(textBox1.Text);
            return new CourseCRUD(ID);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            CourseCRUD courseCRUD = Input();
            courseCRUD.Delete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseCRUDform form = new CourseCRUDform();
            form.ShowDialog();
        }
    }
}

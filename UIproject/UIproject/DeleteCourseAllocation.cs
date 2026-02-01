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
    public partial class DeleteCourseAllocation : Form
    {
        public DeleteCourseAllocation()
        {
            InitializeComponent();
            Data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public courseAllocation Input()
        {
            int ID = int.Parse(textBox1.Text);
            return new courseAllocation(ID);
        }
        public void Data()
        {
            string query =courseAllocation.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            courseAllocation C = Input();
            C.Delete();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            courseAllocationCRUDform form = new courseAllocationCRUDform();
            form.ShowDialog();
        }

        private void DeleteCourseAllocation_Load(object sender, EventArgs e)
        {

        }
    }
}

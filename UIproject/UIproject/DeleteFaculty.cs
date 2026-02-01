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
    public partial class DeleteFaculty : Form
    {
        public DeleteFaculty()
        {
            InitializeComponent();
            Data();
        }

        private void DeleteFaculty_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            FacultyCRUD F = Input();
            F.Delete();
        }
        public FacultyCRUD Input()
        {
            int facultyID=int.Parse(textBox1.Text);
            return new FacultyCRUD(facultyID);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string query = FacultyCRUD.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyCRUDform facultyCRUDform = new FacultyCRUDform();
            facultyCRUDform.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

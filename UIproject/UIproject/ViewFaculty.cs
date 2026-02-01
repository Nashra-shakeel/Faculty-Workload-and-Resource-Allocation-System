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
    public partial class ViewFaculty : Form
    {
        public ViewFaculty()
        {
            InitializeComponent();
            Data();
        }

        private void ViewFaculty_Load(object sender, EventArgs e)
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
            FacultyCRUDform form = new FacultyCRUDform();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

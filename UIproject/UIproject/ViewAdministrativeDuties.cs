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
    public partial class ViewAdministrativeDuties : Form
    {
        public ViewAdministrativeDuties()
        {
            InitializeComponent();
            Data();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdministrativeDutiesCRUDForm from = new AdministrativeDutiesCRUDForm();
            from.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string query = AdministrativeDuties.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

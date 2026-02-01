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
    public partial class DeleteAdministrativeDuties : Form
    {
        public DeleteAdministrativeDuties()
        {
            InitializeComponent();
            Data();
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
        public AdministrativeDuties Input()
        {
            int ID = int.Parse(textBox1.Text);
            return new AdministrativeDuties(ID);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            AdministrativeDuties D = Input();
            D.Delete();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdministrativeDutiesCRUDForm form= new AdministrativeDutiesCRUDForm();
            form.ShowDialog();
        }
        private void DeleteAdministrativeDuties_Load(object sender, EventArgs e)
        {

        }
    }
}

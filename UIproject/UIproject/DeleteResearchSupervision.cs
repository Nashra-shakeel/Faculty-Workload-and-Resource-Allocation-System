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
    public partial class DeleteResearchSupervision : Form
    {
        public DeleteResearchSupervision()
        {
            InitializeComponent();
            Data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string query = ResearchSuperv.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        public ResearchSuperv Input()
        {
            int ID=int.Parse(textBox1.Text);
            return new ResearchSuperv(ID);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ResearchSupervisionCRUDform form = new ResearchSupervisionCRUDform();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;

            }
            ResearchSuperv D= Input();
            D.Delete();
        }

        private void DeleteResearchSupervision_Load(object sender, EventArgs e)
        {

        }
    }
}

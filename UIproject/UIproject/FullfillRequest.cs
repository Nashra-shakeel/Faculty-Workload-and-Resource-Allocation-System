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
    public partial class FullfillRequest : Form
    {
        public FullfillRequest()
        {
            InitializeComponent();
            Request();
            Data();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void Request()
        {
            string query = FulfillRequestClass.RequestID();
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["request_id"].ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin admin = new Admin();
            admin.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int requestID = int.Parse(comboBox1.SelectedItem.ToString());
            if (string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill the field");
            }
            FulfillRequestClass F=new FulfillRequestClass(requestID);
            F.Update();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string query =FulfillRequestClass.view();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void FullfillRequest_Load(object sender, EventArgs e)
        {

        }
    }
}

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
    public partial class ViewResourceRequest : Form
    {
        public ViewResourceRequest()
        {
            InitializeComponent();
            IDName();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string IDname=comboBox1.SelectedItem.ToString();
            FacultyClass F=new FacultyClass(IDname);
            string query = F.Request();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void IDName()
        {
            string query = $"SELECT faculty_id,name FROM faculty";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["faculty_id"].ToString() + " " + reader["name"].ToString());

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyRequestOptions options=new FacultyRequestOptions();
            options.ShowDialog();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
    }

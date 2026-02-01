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
    public partial class FacultyRequest : Form
    {
        public FacultyRequest()
        {
            InitializeComponent();
            Data();
            RequestID();
            Status();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Data()
        {
            string query = $"SELECT r.request_id,f.name,c.item_name,r.quantity,l.value as status,r.request_date\r\nfrom faculty_requests r inner join faculty f on r.faculty_id=f.faculty_id inner join consumables c \r\non r.item_id=c.consumable_id inner join lookup l on r.status_id=l.lookup_id";
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public void RequestID()
        {
            string query = $"SELECT request_id FROM faculty_requests";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["request_id"].ToString());
            }
        }
        public void Status()
        {
            string query = $"select l.value from lookup l where l.lookup_id=9 or l.lookup_id=10 or l.lookup_id=11";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox2.Items.Add(reader["value"].ToString());
            }
        }
        public FacultyReq input()
        {
            int requestID=int.Parse(comboBox1.SelectedItem.ToString());
            string status=comboBox2.SelectedItem.ToString();
            if (status == null || status == "")
            {
                MessageBox.Show("Please select a status.");
                return null;
            }
            return new FacultyReq(requestID, status);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FacultyReq F = input();
            F.update();
            Data();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODOptions A=new HODOptions();
            A.ShowDialog();
        }

        private void FacultyRequest_Load(object sender, EventArgs e)
        {

        }
    }
}

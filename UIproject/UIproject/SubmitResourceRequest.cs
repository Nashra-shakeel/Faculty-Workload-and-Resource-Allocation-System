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
    public partial class SubmitResourceRequest : Form
    {
        public SubmitResourceRequest()
        {
            InitializeComponent();
            IDName();
            item();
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
        private void item()
        {
            string query = $"SELECT item_name FROM consumables";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                
                comboBox2.Items.Add(reader["item_name"].ToString());
            }
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        public FacultyClass Input()
        {
            string IDname=comboBox1.SelectedItem.ToString();
            string item=comboBox2.SelectedItem.ToString();
            int Quantity = int.Parse(textBox4.Text);
            string DateTime=textBox3.Text;
            return new FacultyClass(IDname, item, Quantity, DateTime);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FacultyClass I = Input();
            I.Insert();
        }

        private void SubmitResourceRequest_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_Enter_1(object sender, EventArgs e)
        {
            if (textBox3.Text == "YYYY:MM:DD HH:MM:SS")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_Enter(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyRequestOptions req=new FacultyRequestOptions();
            req.ShowDialog();
        }
    }
}

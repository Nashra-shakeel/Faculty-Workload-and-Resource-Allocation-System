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
    public partial class DeleteResourceRequest : Form
    {
        public DeleteResourceRequest()
        {
            InitializeComponent();
            IDName();
            item();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
            string query = $"SELECT consumable_id,item_name FROM consumables";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {

                comboBox2.Items.Add(reader["consumable_id"].ToString() + " " + reader["item_name"].ToString());
            }
        }
        public FacultyClass Input()
        {
            string IDname=comboBox1.SelectedItem.ToString();
            string Item=comboBox2.SelectedItem.ToString();
            return new FacultyClass(IDname, Item);

        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(comboBox2.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            FacultyClass D = Input();
            D.Delete();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyRequestOptions Options = new FacultyRequestOptions();
            Options.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DeleteResourceRequest_Load(object sender, EventArgs e)
        {

        }
    }
}

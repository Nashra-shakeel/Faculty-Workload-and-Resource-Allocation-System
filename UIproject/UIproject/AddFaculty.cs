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
    public partial class AddFaculty : Form
    {
        public AddFaculty()
        {
            InitializeComponent();
            designation();
        }

        
        public FacultyCRUD Input()
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            int contact = int.Parse(textBox4.Text);
            string designation = comboBox1.SelectedItem.ToString();
            string reasearch = textBox3.Text;
            int teaching=int.Parse(textBox5.Text);
            return new FacultyCRUD(name,email,contact,designation, reasearch, teaching);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            FacultyCRUD F = Input();
            F.Insert();
        }
        private void designation()
        {
            string query = $"Select l.value from lookup l where l.lookup_id > 3 and l.lookup_id< 8";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["value"].ToString());
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin admin = new Admin();
            admin.Show();
        }

        private void AddFaculty_Load(object sender, EventArgs e)
        {

        }
    }
}

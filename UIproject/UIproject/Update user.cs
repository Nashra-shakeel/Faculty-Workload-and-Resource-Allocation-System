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
    public partial class Update_user : Form
    {
        public Update_user()
        {
            InitializeComponent();
            Role();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Please fill all the fields");
            }
            UserCrud user = Input();
            user.Update();
        }
        public UserCrud Input()
        {
            int user_id = int.Parse(textBox5.Text);
            string username = textBox1.Text;
            string email = textBox2.Text;
            string password = textBox3.Text;
            string role=comboBox1.SelectedItem.ToString();
            return new UserCrud(user_id,username, password, email, role);
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Update_user_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserCRUDform form = new UserCRUDform();
            form.ShowDialog();
        }
        private void Role()
        {
            string query = $"select l.value from lookup l where l.lookup_id=2";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["value"].ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            viewUser viewUser = new viewUser();
            viewUser.ShowDialog();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

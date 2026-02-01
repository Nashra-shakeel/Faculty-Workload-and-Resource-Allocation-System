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
    public partial class DeleteUser : Form
    {
        public DeleteUser()
        {
            InitializeComponent();
            Data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            UserCrud user = Input();
            user.Delete();
        }
        public UserCrud Input()
        {
            int user_id = int.Parse(textBox1.Text);;
            return new UserCrud(user_id);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UserCRUDform form = new UserCRUDform();
            form.ShowDialog();
        }
        public void Data()
        {
            string query = UserCrud.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void DeleteUser_Load(object sender, EventArgs e)
        {

        }
    }
    
}

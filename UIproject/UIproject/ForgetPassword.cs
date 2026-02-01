using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace UIproject
{
    public partial class ForgetPassword : Form
    {
        public ForgetPassword()
        {
            InitializeComponent();
        }
       public ForgetPass Input()
        {
            string username = textBox1.Text;
            string email = textBox2.Text;
            int roleid = int.Parse(textBox3.Text);
            string password = textBox4.Text;
            string hashedPass = ForgetPass.HashPassword(password);
            return new ForgetPass(username, email, roleid, hashedPass);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ForgetPass f=Input();
            f.Update();
            
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

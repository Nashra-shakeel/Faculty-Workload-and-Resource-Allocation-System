using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Security.Cryptography;

namespace UIproject
{
    public partial class login2 : Form
    {
        public login2()
        {
            InitializeComponent();
        }
        private void login2_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        public login Input()
        {
            string username = textBox1.Text;
            string password = textBox2.Text;
            return new login(username,password);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            login L = Input();
            int roleId = L.role();
            if (roleId == 1)
            {
                this.Hide();
                Admin admin = new Admin();
                admin.ShowDialog();
                
            }
            else if (roleId == 2)
            {
                this.Hide();
                HODOptions adminOption = new HODOptions();
                adminOption.ShowDialog();
            }
            else if (roleId == 3)
            {
                this.Hide();
                FacultyMember FacultyOption = new FacultyMember();
                FacultyOption.ShowDialog();
            }
            else 
            {
                MessageBox.Show("User Does Not Exist");
            }
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ForgetPassword forgetPassword = new ForgetPassword();
            forgetPassword.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }
        
    }
}

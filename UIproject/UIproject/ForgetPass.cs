using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class ForgetPass
    {
        public string username {  get; set; }
        public string password {  get; set; }
        public int roleid {  get; set; }
        public string email {  get; set; }
        public ForgetPass(string username, string password, int roleid, string email)
        {
            this.username = username;
            this.password = password;
            this.roleid = roleid;
            this.email = email;
        }
        public void Update()
        {
            if (!email.Contains("@"))
            {
                MessageBox.Show("Email must contain '@' symbol.");
                return;
            }
            string pass=HashPassword(password);
            string query = $"UPDATE users SET password_hash='{pass}' WHERE username = '{username}' AND email='{email}' AND role_id={roleid} ";
            var reader = DatabaseHelper.Instance.Update(query);
            if (reader > 0)
            {
                success success = new success();
                success.ShowDialog();
            }
            else
            {
                InvalidCredentials invalidCredentials = new InvalidCredentials();
                invalidCredentials.ShowDialog();
            }
        }
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}

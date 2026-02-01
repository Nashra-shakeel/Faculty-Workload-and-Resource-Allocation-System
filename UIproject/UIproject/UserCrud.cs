using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class UserCrud
    {
        public int user_id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string email {  get; set; }
        public int role_id {  get; set; }
        public string role { get; set; }
        public UserCrud(int user_id, string UserName, string Password, string email, string role)
        {
            this.user_id = user_id;
            this.UserName = UserName;
            this.Password = Password;
            this.email = email;
            this.role = role;
        }
        public UserCrud(string UserName, string Password, string email, string role)
        {
            this.UserName = UserName;
            this.Password = Password;
            this.email = email;
            this.role = role;
        }
        public UserCrud(int user_id)
        {
            this.user_id=user_id;
        }

        public void insert()
        {
            string password = HashPassword(Password);
            string query = $"SELECT lookup_id FROM lookup WHERE value='{role}'";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                role_id = reader.GetInt32(0);
            }
            string checkEmailQuery = $"SELECT COUNT(*) FROM users WHERE email = '{email}'";
            var reader2 = DatabaseHelper.Instance.getData(checkEmailQuery);
            if (reader2.Read() && reader2.GetInt32(0) > 0)
            {
                MessageBox.Show("This email already exists.");
                return;
            }
            string query1 = $"INSERT INTO users (username,email, password_hash,role_id) VALUES ('{UserName}','{email}','{password}',{role_id});";
            var reader1 = DatabaseHelper.Instance.Update(query1);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Delete()
        {
            string query = $"DELETE FROM users WHERE user_id={user_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Update()
        {
            string password = HashPassword(Password);
            string q = $"SELECT lookup_id FROM lookup WHERE value='{role}'";
            var reader = DatabaseHelper.Instance.getData(q);
            if (reader.Read())
            {
                role_id = reader.GetInt32(0);
            }
            string query = $"UPDATE users SET username='{UserName}',email='{email}',password_hash='{password}',role_id={role_id} WHERE user_id={user_id}";
            var reader1 = DatabaseHelper.Instance.Update(query);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Updated Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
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
        public static string View()
        {
            string query = $"SELECT * FROM users";
            return query;
        }
    }
}

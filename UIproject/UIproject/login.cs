using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace UIproject
{
    public class login
    {
        public string username {  get; set; }

        public string password {  get; set; }
        public int rollId {  get; set; }
        public login(string username, string password)
        {
            this.username = username;
            this.password = password;
        }
        public int role()
        {
            string Password = HashPassword(password);
            string query = $"SELECT password_hash,role_id FROM users WHERE username = '{username}' AND password_hash='{Password}'";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                string DBHash = reader.GetString(0);
                rollId = reader.GetInt32(1);

                if (Password == DBHash)
                {
                    return rollId;
                }
                else
                {
                    InvalidCredentials invalidCredentials = new InvalidCredentials();
                    invalidCredentials.ShowDialog();
                    return 0;
                }
            }
            return 0;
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

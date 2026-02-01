using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{

    public class FacultyReq
    {
        public int request_id { get; set; }
        public string status {  get; set; }
        public int status_id {  get; set; }
        public FacultyReq(int request_id, string status)
        {
            this.request_id = request_id;
            this.status = status;
        }
        public void update()
        {
            string q1 = $"SELECT lookup_id FROM lookup WHERE value='{status}'";
            var reader = DatabaseHelper.Instance.getData(q1);
            if (reader.Read())
            {
                 status_id = reader.GetInt32(0);
            }
            string query = $"UPDATE faculty_requests SET status_id={status_id} WHERE request_id = {request_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Updated Successfully");
            }
            else
            {
                MessageBox.Show("Please Check Your Input Again");
            }

        }
    }
}

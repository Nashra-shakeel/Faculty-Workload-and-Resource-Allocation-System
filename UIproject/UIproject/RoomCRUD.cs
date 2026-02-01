using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class RoomCRUD
    {
        public int room_id {  get; set; }
        public string room_name {  get; set; }
        public string room_type {  get; set; }
        public int capacity {  get; set; }
        public RoomCRUD(string room_name,string room_type,int capacity)
        { 
            this.room_name = room_name;
            this.room_type = room_type;
            this.capacity = capacity;
        }
        public RoomCRUD(int room_id, string room_name, string room_type, int capacity)
        {
            this.room_id = room_id;
            this.room_name = room_name;
            this.room_type = room_type;
            this.capacity = capacity;
        }
        public RoomCRUD(int room_id)
        {
            this.room_id = room_id;
        }
        public void Insert()
        {
            string q = $"SELECT COUNT(*) FROM rooms WHERE room_name='{room_name}' AND room_type='{room_type}' AND capacity={capacity}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Room is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO rooms (room_name,room_type,capacity) VALUES ('{room_name}','{room_type}',{capacity})";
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
        public void Update()
        {
            string q = $"SELECT COUNT(*) FROM rooms WHERE room_name='{room_name}' AND room_type='{room_type}' AND capacity={capacity}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Room is Already Added");
                    return;
                }
            }
            string query = $"UPDATE rooms SET room_name='{room_name}',room_type='{room_type}',capacity={capacity} WHERE room_id={room_id}";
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
        public void Delete()
        {
            string query = $"DELETE FROM rooms WHERE room_id={room_id}";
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
        public static string View()
        {
            string query= $"SELECT * FROM rooms";
            return query;
        }
    }
}

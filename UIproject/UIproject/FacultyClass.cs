using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Collections;
using System.Diagnostics.Contracts;

namespace UIproject
{
    public class FacultyClass
    {
        public string IDname { get; set; }
        public int ID { get; set; }
        public string itemName { get; set; }
        public int C_id { get; set; }
        public int quantity { get; set; }
        public string DateTime { get; set; }
        public int status_id = 8;
        public int request_id { get; set; }
        public string ItemIDname {  get; set; }
        public static int stocks = 50;
        public FacultyClass(string iDname, string itemName, int quantity, string dateTime)
        {
            IDname = iDname;
            this.itemName = itemName;
            this.quantity = quantity;
            DateTime = dateTime;
        }
        public FacultyClass(string iDname, string itemName, int quantity, string dateTime, int request_id)
        {
            IDname = iDname;
            this.itemName = itemName;
            this.quantity = quantity;
            DateTime = dateTime;
            this.request_id = request_id;
        }
        public FacultyClass(string IDname)
        {
            this.IDname = IDname;
        }
        public FacultyClass(string IDname,string ItemIDname)
        {
            this.IDname = IDname;
            this.ItemIDname= ItemIDname;
        }
        public void Insert()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string query = $"SELECT consumable_id FROM consumables WHERE item_name='{itemName}'";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                C_id = reader.GetInt32(0);
                if (stocks < quantity)
                {
                    MessageBox.Show("Not enough stock available");
                    return;
                }
                stocks -= quantity;
                if (stocks < 10)
                {
                    MessageBox.Show($"Stock is running low. Notify the admin");
                }
                string query1 = $"INSERT INTO faculty_requests (faculty_id,item_id,quantity,status_id,request_date) VALUES ({ID},{C_id},{quantity},{status_id},'{DateTime}')";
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
        }

        public string Schedule()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string q = $"select f.schedule_id,u.name,r.room_name,f.day_of_week,f.start_time,f.end_time from faculty_course_schedule f inner join faculty_courses fc on f.faculty_course_id=fc.faculty_course_id inner join rooms r on r.room_id=f.room_id inner join faculty u on u.faculty_id=fc.faculty_id WHERE u.faculty_id={ID}";
            return q;
        }
        public string courses()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string q = $"Select f.faculty_course_id,u.name,c.course_name,concat(s.term,\" \",s.year) as semester From faculty_courses f inner join faculty u on f.faculty_id=u.faculty_id inner join courses c on c.course_id=f.course_id inner join semesters s on s.semester_id=f.semester_id WHERE u.faculty_id={ID}";
            return q;
        }
        public string Request()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string q = $"select f.request_id,fa.name,c.item_name,f.quantity,l.value,f.request_date from faculty_requests f inner join faculty fa on f.faculty_id=fa.faculty_id inner join consumables c on c.consumable_id=f.item_id inner join lookup l on l.lookup_id=f.status_id Where f.faculty_id={ID}";
            return q;
        }
        public void Update()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string query = $"SELECT consumable_id FROM consumables WHERE item_name='{itemName}'";
            var reader = DatabaseHelper.Instance.getData(query);
            if (reader.Read())
            {
                C_id = reader.GetInt32(0);
                if (stocks < quantity)
                {
                    MessageBox.Show("Not enough stock available");
                    return;
                }
                stocks -= quantity;
                if (stocks < 10)
                {
                    MessageBox.Show($"Stock is running low. Notify the admin");
                }
                string query1 = $"UPDATE faculty_requests SET faculty_id={ID},item_id={C_id},quantity={quantity},status_id={status_id},request_date='{DateTime}' WHERE request_id={request_id}";
                var reader1 = DatabaseHelper.Instance.Update(query1);
                if (reader1 > 0)
                {
                    MessageBox.Show("Values Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Try Again");

                }
            }
        }
        public void Delete()
        {
            string[] split = IDname.Split(' ');
            ID = int.Parse(split[0]);
            string[] split1 = ItemIDname.Split(' ');
            int ID1 = int.Parse(split1[0]);
            string query = $"DELETE FROM faculty_requests WHERE faculty_id={ID} AND item_id={ID1}";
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
    }
}

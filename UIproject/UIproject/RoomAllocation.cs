using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class RoomAllocation
    {
        public int Allocation_id {  get; set; }
        public int faculty_id {  get; set; }
        public int room_id { get; set; }
        public int semester_id {  get; set; }
        public int reservedHours {  get; set; }
        public RoomAllocation(int faculty_id,int room_id,int reservedHours,int semester_id)
        {
            this.faculty_id = faculty_id;
            this.room_id=room_id;
            this.reservedHours = reservedHours;
            this.semester_id= semester_id;
        }
        public RoomAllocation(int Allocation_id,int faculty_id,int room_id,int semester_id, int reservedHours)
        {
            this.Allocation_id = Allocation_id;
            this.faculty_id = faculty_id;
            this.room_id = room_id;
            this.semester_id = semester_id;
            this.reservedHours = reservedHours;
        }
        public RoomAllocation(int Allocation_id)
        {
            this.Allocation_id=Allocation_id;
        }

        public void Update()
        {
            string q = $"SELECT COUNT(*) FROM faculty_room_allocations WHERE faculty_id = {faculty_id} AND room_id={room_id} AND semester_id={semester_id}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Room is Already Allocated");
                    return;
                }
            }
            if (reservedHours <= 3)
            {
                string q1 = $"UPDATE faculty_room_allocations SET faculty_id = {faculty_id},room_id={room_id},reserved_hours={reservedHours},semester_id={semester_id} WHERE allocation_id={Allocation_id}";
                var reader1 = DatabaseHelper.Instance.Update(q1);
                if (reader1 > 0)
                {
                    MessageBox.Show("Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Try Again");
                }
            }
            else
            {
                MessageBox.Show("Room can be reserved for maximum 3 hours");
            }
        }
        public void Insert()
        {
            string q = $"SELECT COUNT(*) FROM faculty_room_allocations WHERE faculty_id = {faculty_id} AND room_id={room_id} AND semester_id={semester_id}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Room is Already Allocated");
                    return;
                }
            }
            if (reservedHours <= 3)
            {
                string q1 = $"INSERT INTO faculty_room_allocations (faculty_id, room_id,reserved_hours, semester_id) VALUES ({faculty_id}, {room_id},{reservedHours}, {semester_id});";
                var reader1 = DatabaseHelper.Instance.Update(q1);
                if (reader1 > 0)
                {
                    MessageBox.Show("Values Inserted Successfully");
                }
                else
                {
                    MessageBox.Show("Try Again");
                }
            }
            else
            {
                MessageBox.Show("Room can be reserved for maximum 3 hours");
            }    
        }
        public void Delete()
        {
            string q1 = $"DELETE FROM faculty_room_allocations WHERE allocation_id={Allocation_id}";
            var reader1 = DatabaseHelper.Instance.Update(q1);
            if (reader1 > 0)
            {
                MessageBox.Show("Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public static string View()
        {
            string q=$" select fr.allocation_id,fr.faculty_id,f.name,fr.room_id,r.room_name,fr.reserved_hours,fr.semester_id,concat(s.term,\" \",s.year) as semester from faculty_room_allocations fr inner join faculty f on f.faculty_id=fr.faculty_id inner join rooms r on r.room_id=fr.room_id inner join semesters s on s.semester_id=fr.semester_id";
            return q;
        }
    }
}

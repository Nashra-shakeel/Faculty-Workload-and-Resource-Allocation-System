using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class SemesterCRUD
    {
        public int semester_id {  get; set; }
        public string term {  get; set; }
        public int year {  get; set; }
        public SemesterCRUD(string term,int year)
        {
            this.term = term;
            this.year = year;
        }
        public SemesterCRUD(int semester_id, string term, int year)
        {
            this.semester_id = semester_id;
            this.term = term;
            this.year = year;
        }
        public SemesterCRUD(int semester_id)
        {
            this.semester_id=semester_id;
        }
        public void Insert()
        {
            string q = $"SELECT COUNT(*) FROM semesters WHERE term='{term}' AND year={year}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Semester is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO semesters (term,year) VALUES ('{term}',{year});";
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
            string q = $"SELECT COUNT(*) FROM semesters WHERE term='{term}' AND year={year}";
            var reader2 = DatabaseHelper.Instance.getData(q);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Semester is Already Added");
                    return;
                }
            }
            string query = $"UPDATE semesters SET term='{term}',year={year} WHERE semester_id={semester_id}";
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
            string query = $"DELETE FROM semesters WHERE semester_id={semester_id}";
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
            string query= $"Select * FROM semesters";
            return query;
        }
    }
}

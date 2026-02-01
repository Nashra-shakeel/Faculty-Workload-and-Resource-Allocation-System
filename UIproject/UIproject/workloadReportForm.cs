using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public partial class workloadReportForm : Form
    {
        public workloadReportForm()
        {
            InitializeComponent();
        }

        private void workloadReportForm_Load(object sender, EventArgs e)
        {
            string query = "select fs.schedule_id,fs.faculty_course_id,f.name,c.course_name,r.room_name,fs.day_of_week,fs.start_time,fs.end_time from faculty_course_schedule fs inner join faculty_courses fc on fs.faculty_course_id=fc.faculty_course_id inner join rooms r on r.room_id=fs.room_id inner join courses c on c.course_id=fc.course_id inner join semesters s on s.semester_id=fc.semester_id inner join faculty f on fc.faculty_id=f.faculty_id";
            var reader = DatabaseHelper.Instance.getData(query);
            List<workloadReport> obj = new List<workloadReport>();

            while (reader.Read())
            {
                obj.Add(new workloadReport()
                {
                    schedule_id = int.Parse(reader["schedule_id"].ToString()),
                    faculty_course_id = int.Parse(reader["faculty_course_id"].ToString()),
                    faculty_name = reader["name"].ToString(),
                    course_name = reader["course_name"].ToString(),
                    room_name = reader["room_name"].ToString(),
                    day_of_week = reader["day_of_week"].ToString(),
                    start_time = reader["start_time"].ToString(),
                    end_time = reader["end_time"].ToString(),
                });
            }
            this.workloadReportBindingSource.DataSource = obj;
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            reportAnalytics form = new reportAnalytics();
            form.ShowDialog();
        }
    }
}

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
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            if(FacultyClass.stocks<10)
            {
                MessageBox.Show("Stocks are running low.");
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProfileManagement p = new ProfileManagement();
            p.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            CourseCRUDform courseCRUDform = new CourseCRUDform();
            courseCRUDform.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomCRUDform room=new RoomCRUDform();
            room.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            SemesterCRUDform sem=new SemesterCRUDform();
            sem.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsumableCRUDform con=new ConsumableCRUDform();
            con.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            ProjectCRUDform project=new ProjectCRUDform();
            project.ShowDialog();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            FullfillRequest fullfillRequest = new FullfillRequest();
            fullfillRequest.ShowDialog();
        }
    }
}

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
    public partial class HODOptions : Form
    {
        public HODOptions()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODworkload hODworkload = new HODworkload();
            hODworkload.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyRequest facultyRequest = new FacultyRequest();
            facultyRequest.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomAllocationCRUDform roomAlloc = new RoomAllocationCRUDform();
            roomAlloc.ShowDialog();
        }


        private void HODOptions_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
            AdministrativeDutiesCRUDForm admin=new AdministrativeDutiesCRUDForm();
            admin.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            login2 login2 = new login2();
            login2.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            reportAnalytics form=new reportAnalytics();
            form.ShowDialog();
        }
    }
}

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
    public partial class courseAllocationCRUDform : Form
    {
        public courseAllocationCRUDform()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateCourseAllocation update=new UpdateCourseAllocation();
            update.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddcourseAllocation add=new AddcourseAllocation();
            add.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteCourseAllocation delete=new DeleteCourseAllocation();
            delete.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ViewCourseAllocation view=new ViewCourseAllocation();
            view.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODworkload hod=new HODworkload();
            hod.ShowDialog();
        }
    }
}

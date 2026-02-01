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
    public partial class HODworkload : Form
    {
        public HODworkload()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            courseAllocationCRUDform courseAlloc = new courseAllocationCRUDform();
            courseAlloc.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ResearchSupervisionCRUDform researchSupervision = new ResearchSupervisionCRUDform();
            researchSupervision.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Note: only fill this after assigning rooms and courses");
            this.Hide();
            ScheduleMangementCRUDform scheduleForm = new ScheduleMangementCRUDform();
            scheduleForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODOptions hod= new HODOptions();
            hod.ShowDialog();

        }
    }
}

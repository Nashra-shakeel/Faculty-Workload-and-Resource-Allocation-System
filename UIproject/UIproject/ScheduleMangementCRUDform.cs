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
    public partial class ScheduleMangementCRUDform : Form
    {
        public ScheduleMangementCRUDform()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteScheduleManagement del=new DeleteScheduleManagement();
            del.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewScheduleManagement view=new ViewScheduleManagement();
            view.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ScheduleForm add = new ScheduleForm();
            add.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateScheduleManagement update=new UpdateScheduleManagement();
            update.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODOptions hODOptions = new HODOptions();
            hODOptions.ShowDialog();
        }
    }
}

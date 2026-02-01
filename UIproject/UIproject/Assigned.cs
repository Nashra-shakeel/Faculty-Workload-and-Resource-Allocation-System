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
    public partial class Assigned : Form
    {
        public Assigned()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddcourseAllocation courseAssignment = new AddcourseAllocation();
            courseAssignment.ShowDialog();
        }
    }
}

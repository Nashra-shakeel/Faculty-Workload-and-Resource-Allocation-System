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
    public partial class ResearchSupervisionCRUDform : Form
    {
        public ResearchSupervisionCRUDform()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddResearchSupervision add=new AddResearchSupervision();
            add.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateResearchSupervision update = new UpdateResearchSupervision();
            update.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteResearchSupervision del = new DeleteResearchSupervision();
            del.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewResearchSupervision view=new ViewResearchSupervision();
            view.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODOptions hod=new HODOptions();
            hod.ShowDialog();
        }
    }
}

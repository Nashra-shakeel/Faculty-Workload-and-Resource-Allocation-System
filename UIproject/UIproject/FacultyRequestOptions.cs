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
    public partial class FacultyRequestOptions : Form
    {
        public FacultyRequestOptions()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DeleteResourceRequest delete=new DeleteResourceRequest();
            delete.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            SubmitResourceRequest submitResourceRequest = new SubmitResourceRequest();
            submitResourceRequest.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateResourceRequest request=new UpdateResourceRequest();
            request.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewResourceRequest request=new ViewResourceRequest();
            request.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyMember facultyMember=new FacultyMember();
            facultyMember.ShowDialog();
        }
    }
}

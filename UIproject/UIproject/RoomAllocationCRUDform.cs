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
    public partial class RoomAllocationCRUDform : Form
    {
        public RoomAllocationCRUDform()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteRoomAllocation delete= new DeleteRoomAllocation();
            delete.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewRoomAllocation view= new ViewRoomAllocation();
            view.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddRoomAllocation add=new AddRoomAllocation();
            add.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateRoomAllocation update=new UpdateRoomAllocation();
            update.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            HODOptions hod= new HODOptions();
            hod.ShowDialog();
        }
    }
}

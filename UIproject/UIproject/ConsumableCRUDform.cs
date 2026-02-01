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
    public partial class ConsumableCRUDform : Form
    {
        public ConsumableCRUDform()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewConsumable viewConsumable = new ViewConsumable();
            viewConsumable.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            AddConsumable addConsumable = new AddConsumable();
            addConsumable.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateConsumable updateConsumable = new UpdateConsumable();
            updateConsumable.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            DeleteConsumable deleteConsumable = new DeleteConsumable();
            deleteConsumable.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin admin = new Admin();
            admin.ShowDialog();
        }

        private void ConsumableCRUDform_Load(object sender, EventArgs e)
        {

        }
    }
}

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
    public partial class DeleteRoomAllocation : Form
    {
        public DeleteRoomAllocation()
        {
            InitializeComponent();
            Data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public RoomAllocation Input()
        {
            int ID = int.Parse(textBox1.Text);
            return new RoomAllocation(ID);
        }
        public void Data()
        {
            string query = RoomAllocation.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            RoomAllocation D= Input();
            D.Delete();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomAllocationCRUDform form= new RoomAllocationCRUDform();
            form.ShowDialog();
        }

        private void DeleteRoomAllocation_Load(object sender, EventArgs e)
        {

        }
    }
}

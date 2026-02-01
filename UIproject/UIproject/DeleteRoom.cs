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
    public partial class DeleteRoom : Form
    {
        public DeleteRoom()
        {
            InitializeComponent();
            Data();
        }

        private void DeleteRoom_Load(object sender, EventArgs e)
        {

        }
        public void Data()
        {
            string query = RoomCRUD.View();
            var reader = DatabaseHelper.Instance.getData(query);
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
        }
        public RoomCRUD Input()
        {
            int ID = int.Parse(textBox1.Text);
            return new RoomCRUD(ID);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomCRUDform form = new RoomCRUDform();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill the field");
                return;
            }
            RoomCRUD del = Input();
            del.Delete();
        }
    }
}

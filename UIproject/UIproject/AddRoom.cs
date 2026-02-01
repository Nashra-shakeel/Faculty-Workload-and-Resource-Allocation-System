using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UIproject
{
    public partial class AddRoom : Form
    {
        public AddRoom()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public RoomCRUD Input()
        {
            string name=textBox1.Text;
            string type=comboBox1.SelectedItem.ToString();
            int capacity = int.Parse(textBox3.Text);
            return new RoomCRUD(name, type, capacity);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            RoomCRUD E= Input();
            E.Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomCRUDform roomCRUDform = new RoomCRUDform();
            roomCRUDform.ShowDialog();
        }

        private void AddRoom_Load(object sender, EventArgs e)
        {

        }
    }
}

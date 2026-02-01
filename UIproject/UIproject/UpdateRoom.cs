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
    public partial class UpdateRoom : Form
    {
        public UpdateRoom()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        public RoomCRUD Input()
        {
            int room_id=int.Parse(textBox3.Text);
            string room_name = textBox1.Text;
            string type=comboBox1.SelectedItem.ToString();
            int capacity = int.Parse(textBox4.Text);
            return new RoomCRUD(room_id, room_name, type, capacity);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            RoomCRUDform form = new RoomCRUDform();
            form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            RoomCRUD U = Input();
            U.Update();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewRoom view= new ViewRoom();
            view.ShowDialog();
        }

        private void UpdateRoom_Load(object sender, EventArgs e)
        {

        }
    }
}

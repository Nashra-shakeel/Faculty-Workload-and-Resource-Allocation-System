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
    public partial class AddConsumable : Form
    {
        public AddConsumable()
        {
            InitializeComponent();
        }

        private void AddConsumable_Load(object sender, EventArgs e)
        {
        }
        public ConsumableCRUD Input()
        {
            
            string item = textBox1.Text;
            return new ConsumableCRUD(item);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ConsumableCRUD I = Input();
            I.Insert();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsumableCRUDform form = new ConsumableCRUDform();
            form.ShowDialog();
        }
    }
}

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
    public partial class UpdateConsumable : Form
    {
        public UpdateConsumable()
        {
            InitializeComponent();
        }

        private void UpdateConsumable_Load(object sender, EventArgs e)
        {

        }
        public ConsumableCRUD Input()
        {
            int ID = int.Parse(textBox1.Text);
            string item=textBox4.Text;
            return new ConsumableCRUD(ID, item);
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)|| string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            ConsumableCRUD U = Input();
            U.Update();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsumableCRUDform form=new ConsumableCRUDform();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewConsumable view=new ViewConsumable();
            view.ShowDialog();
        }
    }
}

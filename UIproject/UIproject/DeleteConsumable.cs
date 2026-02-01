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
    public partial class DeleteConsumable : Form
    {
        public DeleteConsumable()
        {
            InitializeComponent();
            Data();
        }

        private void DeleteConsumable_Load(object sender, EventArgs e)
        {

        }
        public void Data()
        {
            string query = ConsumableCRUD.View();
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
            ConsumableCRUD D = Input();
            D.Delete();
        }
        public ConsumableCRUD Input()
        {
            int id = int.Parse(textBox1.Text);
            return new ConsumableCRUD(id);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ConsumableCRUDform form = new ConsumableCRUDform();
            form.ShowDialog();
        }
    }
}

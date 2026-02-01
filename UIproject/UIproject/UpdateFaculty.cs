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
    public partial class UpdateFaculty : Form
    {
        public UpdateFaculty()
        {
            InitializeComponent();
            designation();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
        public FacultyCRUD Input()
        {
            string name = textBox1.Text;
            string email = textBox2.Text;
            int contact = int.Parse(textBox4.Text);
            string designation = comboBox1.SelectedItem.ToString();
            string reasearch = textBox3.Text;
            int teaching = int.Parse(textBox5.Text);
            int faculty_id=int.Parse(textBox6.Text);
            return new FacultyCRUD(faculty_id,name, email, contact, designation, reasearch, teaching);
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(comboBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox5.Text) || string.IsNullOrEmpty(textBox6.Text))
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            FacultyCRUD F = Input();
            F.Update();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            
        }
        private void designation()
        {
            string query = $"Select l.value from lookup l where l.lookup_id > 3 and l.lookup_id< 8";
            var reader = DatabaseHelper.Instance.getData(query);
            while (reader.Read())
            {
                comboBox1.Items.Add(reader["value"].ToString());
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ViewFaculty view= new ViewFaculty();
            view.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            FacultyCRUDform form= new FacultyCRUDform();
            form.ShowDialog();
        }

        private void UpdateFaculty_Load(object sender, EventArgs e)
        {

        }


    }
}

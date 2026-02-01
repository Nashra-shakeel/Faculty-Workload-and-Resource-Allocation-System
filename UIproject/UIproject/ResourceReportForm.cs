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
    public partial class ResourceReportForm : Form
    {
        public ResourceReportForm()
        {
            InitializeComponent();
        }

        private void ResourceReportForm_Load(object sender, EventArgs e)
        {
            string query = "select f.request_id,fa.faculty_id,fa.name,c.item_name,f.quantity,l.value,f.request_date from faculty_requests f inner join faculty fa on f.faculty_id=fa.faculty_id inner join consumables c on c.consumable_id=f.item_id inner join lookup l on l.lookup_id=f.status_id";
            var reader = DatabaseHelper.Instance.getData(query);
            List<ResourceReport> obj = new List<ResourceReport>();

            while (reader.Read())
            {
                obj.Add(new ResourceReport()
                {
                    request_id = int.Parse(reader["request_id"].ToString()),
                    faculty_id = int.Parse(reader["faculty_id"].ToString()),
                    faculty_name = reader["name"].ToString(),
                    itemName = reader["item_name"].ToString(),
                    quantity = int.Parse(reader["quantity"].ToString()),
                    status = reader["value"].ToString(),
                    DateTime = reader["request_date"].ToString(),
                });
            }

            this.resourceReportBindingSource.DataSource = obj;
            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            reportAnalytics form=new reportAnalytics();
            form.ShowDialog();
        }
    }
}

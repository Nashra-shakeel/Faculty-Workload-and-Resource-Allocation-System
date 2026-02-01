using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class FulfillRequestClass
    {
        public int request_id { get; set; }
        public FulfillRequestClass(int request_id)
        {
            this.request_id = request_id;
        }
        public static string RequestID()
        {
            string q = $"SELECT f.request_id FROM faculty_requests f WHERE f.status_id=9";
            return q ;
        }
        public void Update()
        {
            string query = $"UPDATE faculty_requests SET status_id=11 WHERE request_id={request_id}";
            var reader1 = DatabaseHelper.Instance.Update(query);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Updated Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public static string view()
        {
            string q = $"select f.request_id,fa.faculty_id,fa.name,c.item_name,f.quantity,l.value,f.request_date from faculty_requests f inner join faculty fa on f.faculty_id=fa.faculty_id inner join consumables c on c.consumable_id=f.item_id inner join lookup l on l.lookup_id=f.status_id WHERE f.status_id=9";
            return q ;  
        }
    }
}

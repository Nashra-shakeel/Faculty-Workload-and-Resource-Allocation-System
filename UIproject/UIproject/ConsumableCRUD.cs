using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UIproject
{
    public class ConsumableCRUD
    {
        public int Consumable_id {  get; set; }
        public string item {  get; set; }
        public ConsumableCRUD(int consumable_id, string item)
        {
            Consumable_id = consumable_id;
            this.item = item;
        }
        public ConsumableCRUD(int Consumable_id)
        {
            this.Consumable_id=Consumable_id;
        }
        public ConsumableCRUD(string item)
        { 
            this.item=item;
        }
        public void Insert()

        {
            string q2 = $"SELECT COUNT(*) FROM consumables WHERE item_name='{item}'";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Item is Already Added");
                    return;
                }
            }
            string query1 = $"INSERT INTO consumables (item_name) VALUES ('{item}')";
            var reader1 = DatabaseHelper.Instance.Update(query1);
            if (reader1 > 0)
            {
                MessageBox.Show("Values Inserted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public void Update()
        {
            string q2 = $"SELECT COUNT(*) FROM consumables WHERE item_name='{item}'";
            var reader2 = DatabaseHelper.Instance.getData(q2);
            if (reader2.Read())
            {
                int count = reader2.GetInt32(0);
                if (count > 0)
                {
                    MessageBox.Show("This Item is Already Added");
                    return;
                }
            }
            string query = $"UPDATE consumables SET item_name='{item}' WHERE consumable_id={Consumable_id}";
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
        public void Delete()
        {
            string query = $"DELETE FROM consumables WHERE consumable_id={Consumable_id}";
            var reader3 = DatabaseHelper.Instance.Update(query);
            if (reader3 > 0)
            {
                MessageBox.Show("Values Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Try Again");
            }
        }
        public static string View()
        {
            string query =$"Select * FROM consumables";
            return query;
        }
    }
}

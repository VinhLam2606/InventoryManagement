using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement.models
{
    public class product
    {
        public int productId { get; set; }
        public string productName { get; set; }
        public string unit { get; set; }
        public int quantity { get; set; }
        public double price { get; set; }
        public DateTime createdAt { get; set; }

        public product (int product_id, string product_name, string unitt, int quantity1, double price1, DateTime create_at)
        {
            productId = product_id;
            productName = product_name;
            unit = unitt;
            quantity = quantity1;
            price = price1;
            createdAt = create_at;
        }
    }
}

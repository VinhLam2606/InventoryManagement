using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManagement.models;
using InventoryManagement.repository;
namespace InventoryManagement
{
    public partial class insertProduct : Form
    {
        productRepository productRepo = new productRepository();
        public insertProduct()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string productName = txtProductName.Text.Trim();
            string unit = txtUnit.Text.Trim();

 
            if (string.IsNullOrWhiteSpace(productName) )
            {
                MessageBox.Show("Product name cannot be empty!");
                return;
            }

            if (string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Unit cannot be empty!");
                return;
            }

            int quantity;
            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                MessageBox.Show("Quantity must be a number!");
                return;
            }

            double price;
            if (!double.TryParse(txtPrice.Text.Trim(), out price))
            {
                MessageBox.Show("Price must be a number!");
                return;
            }

            productRepo.createProduct(productName, unit, quantity, price);

            MessageBox.Show("Product inserted successfully!");
        }
    }
}

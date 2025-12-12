using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManagement.repository;
using InventoryManagement.models;
namespace InventoryManagement
{
    public partial class inventoryManagement : Form
    {
        public inventoryManagement()
        {
            InitializeComponent();
        }
        productRepository productRepo = new productRepository();
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            insertProduct insertProductForm = new insertProduct();

            this.Hide();
            insertProductForm.Show();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            int idFind = int.Parse(txtSearch.Text.Trim());

            product product1 = productRepo.findProduct(idFind);

            if (product1 != null)
            {
                dgvInventory.DataSource = new List<product>() { product1 };
            } else
            {
                MessageBox.Show("Product not found");
            }
        }

        private void inventoryManagement_Load(object sender, EventArgs e)
        {

            dgvInventory.DataSource = productRepo.loadProduct();

        }
    }
}

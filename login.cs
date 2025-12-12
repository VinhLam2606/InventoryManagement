using InventoryManagement.repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement
{
    public partial class Form1 : Form
    {
        private userRepository repoUser = new userRepository();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (repoUser.Login(userName, password) != null)
            {
                MessageBox.Show("Login Successfully!");
                inventoryManagement inventoryForm = new inventoryManagement();
                this.Hide();
                inventoryForm.Show();
                
            } else
            {
                MessageBox.Show("Login Fail");
            }
            
        }
    }
}

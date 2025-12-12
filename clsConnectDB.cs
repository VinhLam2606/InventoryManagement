using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement
{
    class clsConnectDB
    {
        public static SqlConnection con;

        public bool openConnection()
        {
            try
            {
                string connectionString = "Data Source=localhost\\SQLEXPRESS;Database=WarehouseDB;Integrated Security=true";
                con = new SqlConnection(connectionString);
                con.Open();
                return true;
            } catch (Exception ex)
            {
                MessageBox.Show("Failed to connect DB: " + ex.Message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
  
            }
            return false;
        }
        public void closeConnection()
        {
            con.Close();
        }
    }
}

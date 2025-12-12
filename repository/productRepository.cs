using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManagement.models;
namespace InventoryManagement.repository
{
    class productRepository
    {
        private clsConnectDB db = new clsConnectDB();
        public product createProduct (string productName, string unit, int quantity, double price)
        {
            if (!db.openConnection()) {
                return null;
            }
            try
            {
                string sql = "INSERT INTO Products(ProductName, Unit, Quantity, Price) VALUES (@_product_name, @_unit, @_quantity, @_price)";
                SqlCommand cmd = new SqlCommand(sql, clsConnectDB.con);
                cmd.Parameters.AddWithValue("@_product_name", productName);
                cmd.Parameters.AddWithValue("@_unit", unit);
                cmd.Parameters.AddWithValue("@_quantity", quantity);
                cmd.Parameters.AddWithValue("@_price", price);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Insert product successfully!");
                } else
                {
                    MessageBox.Show("Failed to intert product!");
                }
            } catch (Exception ex)
            {
                MessageBox.Show("Failed to create product" + ex.Message);
            }
            db.closeConnection();
   
            return null;
        }
        public product findProduct (int id)
        {
            if (!db.openConnection())
            {
                return null;
            }
            string sql = "SELECT * FROM Products WHERE ProductId = @productId";
            SqlCommand cmd = new SqlCommand(sql, clsConnectDB.con);
            cmd.Parameters.AddWithValue("@productId",id);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int productId = (int)reader["ProductId"];
                string productName = (string)reader["ProductName"];
                string unit = (string)reader["Unit"];
                int quantity = (int)reader["Quantity"];
                double price = Convert.ToDouble(reader["Quantity"]);
                DateTime CreatedAt = (DateTime)reader["CreatedAt"];

                product p = new product(productId, productName, unit, quantity, price, CreatedAt);
                reader.Close();
                return p;
            }
            db.closeConnection();
            return null;
        }
        public DataTable loadProduct ()
        {
            if (!db.openConnection())
            {
                MessageBox.Show("Failed to load DB");
                return null;
            }
            string sql = "SELECT * FROM products";
            SqlCommand com = new SqlCommand(sql, clsConnectDB.con);
            SqlDataAdapter adapter = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            return dt;
        }
    }
}

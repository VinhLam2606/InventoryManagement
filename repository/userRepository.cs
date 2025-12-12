using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryManagement.models;

namespace InventoryManagement.repository
{
    class userRepository
    {

        clsConnectDB db = new clsConnectDB();
        public user Login (string username, string password)
        {
            if (!db.openConnection())
            {
                return null;
            }
            try
            {
                string sql = "Select * from Users where Username = @Username and PasswordHash = @Password";
                SqlCommand cmd = new SqlCommand(sql, clsConnectDB.con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int userID = (int)reader["UserId"];
                    string userName = (string)reader["Username"];
                    string passWord = (string)reader["PasswordHash"];
                    string Fullname = (string)reader["Fullname"];
                    DateTime CreatedAt = (DateTime)reader["CreatedAt"];

                    user user1 = new user(userID, userName, passWord, Fullname, CreatedAt);

                    reader.Close();
                    db.closeConnection();
                    return user1;
                } 

            } catch (Exception ex)
            {
                MessageBox.Show("Login Failed: Invalid Username or Password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }
    }
}

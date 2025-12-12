using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagement.models
{
    public class user
    {
        public int userId { get; set; }
        public string userName { get; set; }
        public string passwordHash { get; set; }
        public  string fullName { get; set; }
        public DateTime createdAt { get; set; }

       public user (int UserId, string UserName, string PasswordHard, string FullName, DateTime CreatedAt)
        {
            userId = UserId;
            userName = UserName;
            passwordHash = PasswordHard;
            fullName = FullName;
            createdAt = CreatedAt;
        }
    }
}

📦 Inventory Management – WinForms + SQL Server

A simple inventory management application built with C# WinForms and SQL Server.
This project provides essential features for managing basic product inventory.

🚀 Features
- Add new products: Enter product name, unit, quantity, and price to store data in the database.
- Search product by ID: Quickly retrieve product details using its unique identifier.
- Display product list: Load and display all products in a DataGridView.
- SQL Server database storage: Product data is stored and managed through SQL Server.

🛠 Technologies Used
- C# WinForms (.NET Framework)
- SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter)
- Repository Pattern Architecture
- Visual Studio

📥 How to Download & Run the Project
1️⃣ Clone the repository
  git clone https://github.com/VinhLam2606/InventoryManagement
  cd InventoryManagement

🗄 2️⃣ Create the Database (SQL Server)
Inside the project, locate the SQL file: InventoryManagementDB.sql

This file contains the script to create the database and Products table.
Run the SQL script:
- Open SQL Server Management Studio (SSMS)
- Connect to your SQL Server
- Click New Query
- Paste or open the content of InventoryManagementDB.sql
- Execute the script (F5)
This will create:
- The database
- The Products table with auto-increment ProductId
🔧 3️⃣ Configure Database Connection

In clsConnectDB.cs, ensure your connection string matches your SQL Server:

string connectionString = "Data Source=localhost\\SQLEXPRESS;Database=InventoryManagementDB;Integrated Security=true";

Change server name or authentication method if needed.

▶️ 4️⃣ Run the Application

Open the .sln file in Visual Studio

Restore NuGet packages if required

Press F5 to run the application

You can now:
✔ Add products
✔ Search products
✔ View product list

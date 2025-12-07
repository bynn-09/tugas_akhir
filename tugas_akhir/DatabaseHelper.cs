using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace tugas_akhir
{
    public class DatabaseHelper
    {
        private static string dbFile = "kasir.db";
        private static string connectionString = $"Data Source={dbFile};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string createProductTable = @"
                    CREATE TABLE IF NOT EXISTS Products (
                        ProductId INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductName TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        Price REAL NOT NULL,
                        Stock INTEGER DEFAULT 0
                    )";

                string createTransactionTable = @"
                    CREATE TABLE IF NOT EXISTS Transactions (
                        TransactionId INTEGER PRIMARY KEY AUTOINCREMENT,
                        TransactionDate TEXT NOT NULL,
                        TotalAmount REAL NOT NULL,
                        DiscountPercent REAL DEFAULT 0,
                        FinalAmount REAL NOT NULL,
                        PaymentMethod TEXT NOT NULL
                    )";

                string createTransactionDetailTable = @"
                    CREATE TABLE IF NOT EXISTS TransactionDetails (
                        DetailId INTEGER PRIMARY KEY AUTOINCREMENT,
                        TransactionId INTEGER,
                        ProductId INTEGER,
                        ProductName TEXT,
                        Quantity INTEGER,
                        Price REAL,
                        Subtotal REAL,
                        FOREIGN KEY (TransactionId) REFERENCES Transactions(TransactionId)
                    )";

                ExecuteNonQuery(conn, createProductTable);
                ExecuteNonQuery(conn, createTransactionTable);
                ExecuteNonQuery(conn, createTransactionDetailTable);

                // Insert sample data
                InsertSampleData(conn);
            }
        }

        private static void InsertSampleData(SQLiteConnection conn)
        {
            string checkData = "SELECT COUNT(*) FROM Products";
            using (SQLiteCommand cmd = new SQLiteCommand(checkData, conn))
            {
                long count = (long)cmd.ExecuteScalar();
                if (count == 0)
                {
                    string[] sampleProducts = {
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Chitato', 'Snack', 10000, 50)",
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Indomie Goreng', 'Makanan instan', 3500, 100)",
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Aqua 600ml', 'Minuman', 4000, 80)",
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Coca Cola', 'Minuman', 7000, 60)",
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Sabun Lifebouy', 'Body Care', 5000, 40)",
                        "INSERT INTO Products (ProductName, Category, Price, Stock) VALUES ('Shampoo Clear', 'Body Care', 18000, 30)"
                    };

                    foreach (var sql in sampleProducts)
                    {
                        ExecuteNonQuery(conn, sql);
                    }
                }
            }
        }

        private static void ExecuteNonQuery(SQLiteConnection conn, string sql)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static DataTable GetProductsByCategory(string category)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                string sql = category == "Semua" 
                    ? "SELECT * FROM Products" 
                    : "SELECT * FROM Products WHERE Category = @category";
                
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    if (category != "Semua")
                        cmd.Parameters.AddWithValue("@category", category);
                    
                    SQLiteDataAdapter adapter = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        public static void SaveTransaction(DateTime date, decimal totalAmount, decimal discountPercent, 
            decimal finalAmount, string paymentMethod, DataTable cartItems)
        {
            using (SQLiteConnection conn = GetConnection())
            {
                conn.Open();
                using (SQLiteTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert transaction
                        string insertTrans = @"INSERT INTO Transactions (TransactionDate, TotalAmount, DiscountPercent, FinalAmount, PaymentMethod) 
                                              VALUES (@date, @total, @discount, @final, @payment)";
                        
                        long transactionId;
                        using (SQLiteCommand cmd = new SQLiteCommand(insertTrans, conn))
                        {
                            cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@total", totalAmount);
                            cmd.Parameters.AddWithValue("@discount", discountPercent);
                            cmd.Parameters.AddWithValue("@final", finalAmount);
                            cmd.Parameters.AddWithValue("@payment", paymentMethod);
                            cmd.ExecuteNonQuery();
                            transactionId = conn.LastInsertRowId;
                        }

                        // Insert transaction details
                        foreach (DataRow row in cartItems.Rows)
                        {
                            string insertDetail = @"INSERT INTO TransactionDetails (TransactionId, ProductId, ProductName, Quantity, Price, Subtotal) 
                                                   VALUES (@transId, @prodId, @prodName, @qty, @price, @subtotal)";
                            
                            using (SQLiteCommand cmd = new SQLiteCommand(insertDetail, conn))
                            {
                                cmd.Parameters.AddWithValue("@transId", transactionId);
                                cmd.Parameters.AddWithValue("@prodId", row["ProductId"]);
                                cmd.Parameters.AddWithValue("@prodName", row["ProductName"]);
                                cmd.Parameters.AddWithValue("@qty", row["Quantity"]);
                                cmd.Parameters.AddWithValue("@price", row["Price"]);
                                cmd.Parameters.AddWithValue("@subtotal", row["Subtotal"]);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
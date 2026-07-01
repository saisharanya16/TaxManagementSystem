using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TaxManagementSystem
{
    internal static class DataAccess
    {
        private static string MasterConnection => "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;";
        private static string TaxDbName => "TaxDB";
        private static string TaxDbConnection => $"Server=(localdb)\\MSSQLLocalDB;Database={TaxDbName};Integrated Security=true;";

        public static void Initialize()
        {
            try
            {
                using (var conn = new SqlConnection(MasterConnection))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = $"IF DB_ID('{TaxDbName}') IS NULL CREATE DATABASE [{TaxDbName}];";
                        cmd.ExecuteNonQuery();
                    }
                }

                using (var conn = new SqlConnection(TaxDbConnection))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"IF OBJECT_ID('dbo.Users','U') IS NULL
                                            CREATE TABLE dbo.Users(
                                                Id INT IDENTITY(1,1) PRIMARY KEY,
                                                Username NVARCHAR(100) UNIQUE NOT NULL,
                                                Password NVARCHAR(100) NOT NULL
                                            );";
                        cmd.ExecuteNonQuery();

                        cmd.CommandText = @"IF OBJECT_ID('dbo.TaxRecords','U') IS NULL
                                            CREATE TABLE dbo.TaxRecords(
                                                Id INT IDENTITY(1,1) PRIMARY KEY,
                                                TaxpayerName NVARCHAR(200),
                                                Income DECIMAL(18,2),
                                                Category NVARCHAR(50),
                                                TaxAmount DECIMAL(18,2),
                                                CreatedAt DATETIME DEFAULT GETDATE()
                                            );";
                        cmd.ExecuteNonQuery();
                    }

                    // Ensure default admin user
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "IF NOT EXISTS(SELECT 1 FROM dbo.Users) INSERT INTO dbo.Users(Username, Password) VALUES(@u,@p);";
                        cmd.Parameters.AddWithValue("@u", "admin");
                        cmd.Parameters.AddWithValue("@p", "admin");
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database initialization failed: " + ex.Message);
            }
        }

        public static bool ValidateUser(string username, string password)
        {
            using (var conn = new SqlConnection(TaxDbConnection))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM dbo.Users WHERE Username=@u AND Password=@p";
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", password);
                    var result = (int)cmd.ExecuteScalar();
                    return result > 0;
                }
            }
        }

        public static void SaveTaxRecord(string name, decimal income, string category, decimal taxAmount)
        {
            using (var conn = new SqlConnection(TaxDbConnection))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO dbo.TaxRecords(TaxpayerName, Income, Category, TaxAmount) VALUES(@n,@i,@c,@t)";
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@i", income);
                    cmd.Parameters.AddWithValue("@c", category);
                    cmd.Parameters.AddWithValue("@t", taxAmount);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable GetTaxRecords()
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(TaxDbConnection))
            {
                conn.Open();
                using (var da = new SqlDataAdapter("SELECT Id, TaxpayerName, Income, Category, TaxAmount, CreatedAt FROM dbo.TaxRecords ORDER BY CreatedAt DESC", conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}

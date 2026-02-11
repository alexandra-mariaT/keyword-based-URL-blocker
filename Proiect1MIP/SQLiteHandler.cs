using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace Proiect1MIP
{
    internal class SQLiteHandler
    {
        private static SQLiteHandler instance;
        private static SQLiteConnection con;

        private SQLiteHandler()
        {
            Console.WriteLine("DB instance created.");
        }

        public static SQLiteHandler GetInstance()
        {
            if (instance == null)
                instance = new SQLiteHandler();
            return instance;
        }

        public static void ConnectToDb(string dbPath)
        {
            if (con == null || con.State != System.Data.ConnectionState.Open)
            {
                con = new SQLiteConnection($"Data Source={dbPath};Version=3;");
                con.Open();
            }
        }

        public static void DisconnectFromDb()
        {
            if (con != null && con.State != System.Data.ConnectionState.Closed)
                con.Close();
        }

        public static async Task<List<string>> GetAllKeywords()
        {
            List<string> keywords = new List<string>();

            try
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "SELECT Word FROM Keywords";
                    using (var rd = await cmd.ExecuteReaderAsync())
                    {
                        while (await rd.ReadAsync()) 
                            keywords.Add(rd.GetString(0));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return keywords;
        }

        public static void DeleteKeyword(string k)
        {
            try
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Keywords WHERE Word = @keyword";
                    cmd.Parameters.AddWithValue("@keyword", k);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void AddKeyword(string k)
        {
            try
            {
                using (var cmd = con.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Keywords (Word) VALUES (@keyword)";
                    cmd.Parameters.AddWithValue("@keyword", k);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static void SeedDatabase()
        {
            try
            {
                string[] testWords = { "social", "gaming", "bet", "forbidden" };

                using (var cmd = con.CreateCommand())
                {
                    foreach (var word in testWords)
                    {
                        cmd.CommandText = "INSERT OR IGNORE INTO Keywords (Word) VALUES (@w)";
                        cmd.Parameters.Clear();
                        cmd.Parameters.AddWithValue("@w", word);
                        cmd.ExecuteNonQuery();
                    }
                }
                Console.WriteLine("Database seeded successfully with test keywords.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Seed Error: {ex.Message}");
            }
        }
    }
}
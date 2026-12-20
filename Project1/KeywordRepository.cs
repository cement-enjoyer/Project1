using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Project1
{
    public class KeywordRepository
    {
        private static readonly Lazy<KeywordRepository> instance = new Lazy<KeywordRepository>(() => new KeywordRepository());

        public static KeywordRepository Instance
        {
            get { return instance.Value; }
        }

        private readonly string connectionString;

        private KeywordRepository()
        {
            string cale = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "blocked.db");

            connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = cale
            }.ToString();
        }

        public Task InitializeAsync()
        {
            return Task.Run(() =>
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                        CREATE TABLE IF NOT EXISTS Keywords (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
                        );";

                        command.ExecuteNonQuery();
                    }
                }
            });
        }

        public Task<List<string>> GetAllAsync()
        {
            return Task.Run(() =>
            {
                List<string> lista = new List<string>();

                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText =
                            "SELECT Keyword FROM Keywords ORDER BY Keyword";

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(reader.GetString(0));
                            }
                        }
                    }
                }

                return lista;
            });
        }

        public Task<bool> AddAsync(string keyword)
        {
            return Task.Run(() =>
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText = @"
                        INSERT INTO Keywords (Keyword)
                        VALUES (@keyword)
                        ON CONFLICT(Keyword) DO NOTHING;";

                        command.Parameters.AddWithValue("@keyword", keyword);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            });
        }

        public Task<bool> DeleteAsync(string keyword)
        {
            return Task.Run(() =>
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();

                    using (var command = connection.CreateCommand())
                    {
                        command.CommandText =
                            "DELETE FROM Keywords WHERE Keyword = @keyword";

                        command.Parameters.AddWithValue("@keyword", keyword);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            });
        }
    }
}

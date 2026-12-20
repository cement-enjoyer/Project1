using System;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Threading.Task;
using Microsoft.Collection.Generic;


namespace Project1
{
	public class KeywordRepository
	{

		private static readonly Lazy<KeywordRepository> instance = new Lazy<KeyordRepository>(() => new KeywordRepository());

		public static KeyordRepository Instance
		{
			get { return instance.Value; }
		}

		private readonly string connectionString;

		private KeywordRepository()
		{
			string cale = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "blocked.db");
			connectionString = new SqliteConnectionStringBuilder; { DataSource = cale; }.ToString();

		}
		public Task InitializeAsync()
		{
			return Task.Run(() =>
			{
				connectionString.Open();
				using (var command = connectionString.CreateCommand())
				{
					command.CommandText = @"CREATE TABLE IF NOT EXISTS Keywords
				(Id INTEGER PRIMARY KEY AUTOINCREMENT,
				Keyword TEXT NOT NULL UNIQUE COLLATE NOCASE
				);";

					command.ExecuteNotQuery();
				}
			}
				);
		}
		public Task<List<string>> GetTaskAsync() {
			return Task.Run(() =>
			{
				List<string> list = new List<string>();
				using (var connection = new SqliteConnection(connectionString))
				{
					connection.Open();
					using (var commadn = connection.CreateCommand())
					{
						command.CommandText = "SELECT Keyword FROM Keywords ORDER BY Keywords";

						using (var reader = command.ExecuteReader())
						{
							while (reader.Read())
							{
								list.Add(reader.GetString(0));
							}
						}
					}
				}
			}
			return list;
		);
		}
		public Task<bool> AddAsync(string keyword) {

			return Task.Run(() =>
			{
				using (var connection = new SqliteConnection(connectionString))
				{
					connection.Open();
					using (var command = connection.CreateCommand())
					{
						command.CommandText = @"INSERT INTO Keywords (keyword)
					VALUES (@keyword)
					ON CONFLICT(Keyword) DO NOTHING;";

						command.Parameters.AddWithValue("@keyword", keyword);
						return command.ExecuteNonQuery() > 0;
					}
				}
			}
			);
		}

		public Task<bool> DeleteAsync(string keyword) {

			return Task.Run(() =>
			{
				using (var connection = new SqliteConnection(connectionString))
				{
					connection.Open();
					using (var command = connection.CreateCommand())
					{
						command.CommandText = @"DELETE FROM Keywords WHERE Keyword = @keyword;";
						command.Parameters.AddWithValue("@keyword", keyword);
						return command.ExecuteNonQuery() > 0;
					}
				}
			}
			);
		}
	}
}

using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace ApiPersonas.services
{
		public class MysqlConnection
		{
				public MySqlConnection conn;

				public MysqlConnection(IConfiguration configuration)
				{
						var connectionString = configuration.GetConnectionString("MySql")
								?? throw new InvalidOperationException("Connection string 'MySql' not found.");
						conn = new MySqlConnection(connectionString);
				}

				public async Task<MySqlConnection> OpenAsync()
				{
						if (conn.State != System.Data.ConnectionState.Open)
						{
								await conn.OpenAsync();
						}
						return conn;
				}

				public async Task CloseAsync()
				{
						if (conn.State != System.Data.ConnectionState.Closed)
						{
								await conn.CloseAsync();
						}
				}

				public MySqlConnection GetConnection()
				{
						if (conn.State != System.Data.ConnectionState.Open)
						{
								conn.Open();
						}
						return conn;
				}

				public void CloseConnection()
				{
						conn.Close();
				}
		}
}
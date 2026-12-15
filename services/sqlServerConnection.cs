using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ApiPersonas.services
{
    public class SqlServerConnection
    {
        public SqlConnection conn;

        public SqlServerConnection(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("SqlServer") ?? "";
            conn = new SqlConnection(connectionString);
        }

        public async Task<SqlConnection> ConnectionOpenAsync()
        {
            if (conn.State != ConnectionState.Open)
            {
                await conn.OpenAsync();
            }
            return conn;
        }

        public async Task ConnectionCloseAsync()
        {
            if (conn.State != ConnectionState.Closed)
            {
                await conn.CloseAsync();
            }
        }

        public SqlConnection ConnectionOpen()
        {
            if (conn.State != ConnectionState.Open)
            {
                conn.Open();
            }
            return conn;
        }

        public void ConnectionClose()
        {
            if(conn.State != ConnectionState.Closed)
                conn.Close();
        }
    }
}
using Npgsql;
using System.Data;

namespace BrokerApp.Scripts
{
    public class DBHelper
    {
        private NpgsqlConnection conn = new NpgsqlConnection("Server=localhost;Port=5432;User Id=postgres;Password=admin;Database=HoloHolo;");
        
        public void OpenConnection()
        {
            conn.Open();
        }

        public void CloseConnection()
        {
            if (conn.State == ConnectionState.Open) conn.Close();
        }

        public NpgsqlConnection GetConnection() => conn;
    }
}

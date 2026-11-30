using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough 
{
    public class DatabaseHelper
    {
        private string connString = "server=localhost;user=root;database=mechanic;port=3306;password=12345;Allow User Variables=True;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connString);
        }
    }
}
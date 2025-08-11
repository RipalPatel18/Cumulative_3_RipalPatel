using MySql.Data.MySqlClient;

namespace Cumulative_3_RipalPatel.Models
{
    public class SchoolDbContext
    {
        private static string User { get; } = "root";
        private static string Password { get; } = "";
        private static string Database { get; } = "schooldb";
        private static string Server { get; } = "localhost";
        private static string Port { get; } = "3306";

        protected static string ConnectionString => $"server={Server};user={User};database={Database};port={Port};password={Password};convert zero datetime=True";

        /// <summary>
        /// Returns a connection to the school database.
        /// </summary>
        public MySqlConnection AccessDatabase()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
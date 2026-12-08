using Microsoft.Data.SqlClient;

namespace scholarship_Application.Data
{
    public static class Db
    {
        private const string Server =
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Trusted_Connection=True;";

        public const string DatabaseName = "TarlacScholarship";

        public static SqlConnection Open()
        {
            SqlConnection connection = new(
                $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={DatabaseName};Integrated Security=True");
            connection.Open();
            return connection;
        }

        public static void EnsureCreated()
        {
            using (SqlConnection master = new(Server))
            {
                master.Open();
                using SqlCommand create = new(
                    $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}]", master);
                create.ExecuteNonQuery();
            }
        }
    }
}

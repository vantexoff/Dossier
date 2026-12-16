using Microsoft.Data.SqlClient;

namespace DossierApp
{
    public static class Database
    {
        private const string ConnectionString = @"Server=localhost;Database=DossierDb;Trusted_Connection=True;TrustServerCertificate=True;";

        public static List<Person> GetAll()
        {
            var list = new List<Person>();

            using var conn = new SqlConnection(ConnectionString);
            conn.Open();

            using var cmd = new SqlCommand(
                "SELECT Id, FullName, WarCrimes, PhotoUrl FROM Dossier ORDER BY Id", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Person
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.IsDBNull(1) ? "" : reader.GetString(1),
                    WarCrimes = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    PhotoUrl = reader.IsDBNull(3) ? "" : reader.GetString(3)
                });
            }

            return list;
        }
    }
}

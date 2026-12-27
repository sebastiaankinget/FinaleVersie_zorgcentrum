using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Zorgcentrum.domein;
/*
namespace infrastructuur
{
    public interface IPatientRepository
    {
        Patient? GetByRijksregisternummer(string rijksregisternummer);
    }
    public class PatientRepository : IPatientRepository
    {
        private string _connectionString;

        public IReadOnlyCollection<Patient> GetAll()
        {
            throw new NotImplementedException();
        }

     public Patient? GetByRijksregisternummer(string rijksregisternummer)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);

                const string sql = @"
                SELECT  p.Rijksregisternummer,
                        p.Voornaam,
                        p.Naam,
                        p.Afdelingen

                FROM Patienten p
                LEFT JOIN AfdelingenVoorPatient ap
                    ON p.rijksregisternummer = ap.Rijksregisternummer
                WHERE p.Rijksregisternummer = @Rijksregisternummer";

                using SqlCommand command = new(sql, connection);

                command.Parameters.AddWithValue("@Rijksregisternummer", rijksregisternummer);

                connection.Open();

                using SqlDataReader reader = command.ExecuteReader();

                if (!reader.Read())
                    return null;

                return MapPatient(reader);
            } 
            catch (Exception ex)
            {
                throw new ArgumentException(
                    "Fout bij ophalen van patient.",
                    ex);
            }
        }




    

        public void InsertPatient(string rijksregisternummer, string Voornaam, string Naam)
        {
            const string insertSql = "INSERT INTO dbo.Patienten (rijksregisternummer, Voornaam, Naam) VALUES (@rijksregisternummer, @Voornaam, @Naam);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    insertCommand.Parameters.Add("@Voornaam", SqlDbType.VarChar).Value = Voornaam;
                    insertCommand.Parameters.Add("@Naam", SqlDbType.VarChar).Value = Naam;

                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Patiënt {Naam}, {Voornaam} toegevoegd.");
                }
            }
        }

        

        public void InsertAfdelingenVoorPatient(string rijksregisternummer, string afdelingCode)
        {
            const string insertSql = "INSERT INTO dbo.AfdelingenVoorPatient (Rijksregisternummer, AfdelingCode) VALUES (@Rijksregisternummer, @AfdelingCode);";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    insertCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    int rowsAffected = insertCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afdeling {afdelingCode} voor Patiënt met rijksregisternummer {rijksregisternummer} toegevoegd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }
        }

        public void UpdatePatient(string rijksregisternummer)
        {
            const string updateSql = "UPDATE dbo.Patienten SET Voornaam = @Voornaam, Naam = @Naam WHERE Rijksregisternummer = @Rijksregisternummer;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Patiënt met rijksregisternummer {rijksregisternummer} geüpdatet.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }
        }
        
        public void DeletePatient(string rijksregisternummer)
        {
            const string deleteSql = "DELETE FROM dbo.Patienten WHERE Rijksregisternummer = @Rijksregisternummer;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Patiënt met rijksregisternummer {rijksregisternummer} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }
        }

        public void DeleteAfdelingenVoorPatient(string rijksregisternummer, string afdelingCode)
        {
            const string deleteSql = "DELETE FROM dbo.AfdelingenVoorPatient WHERE Rijksregisternummer = @Rijksregisternummer AND AfdelingCode = @AfdelingCode;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    deleteCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afdeling {afdelingCode} voor Patiënt met rijksregisternummer {rijksregisternummer} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }
        }

        public void PrintPatient(Patient patient)
        {
            const string queryString = "SELECT Rijksregisternummer, Voornaam, Naam FROM dbo.Patienten ORDER BY Naam DESC;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(queryString, connection))
            {
                connection.Open();
                Console.WriteLine("Patiënten ophalen...");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["Rijksregisternummer"]}\t{reader["Voornaam"]}\t{reader["Naam"]}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geen patiënten gevonden.");
                    }
                }
            }
        }
    }
}*/
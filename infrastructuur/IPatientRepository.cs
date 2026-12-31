using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using Zorgcentrum.domein;
/*
namespace infrastructuur
{
    public interface IPatientRepository
    {
        Patient? GetByRijksregisterNr(string rijksregisterNr);
    }
    public class PatientRepository : IPatientRepository
    {
        private string _connectionString;

        public IReadOnlyCollection<Patient> GetAll()
        {
            throw new NotImplementedException();
        }

     public Patient? GetByRijksregisterNr(string rijksregisterNr)
        {
            try
            {
                using SqlConnection connection = new(_connectionString);

                const string sql = @"
                SELECT  p.RijksregisterNr,
                        p.Voornaam,
                        p.Naam,
                        p.Afdelingen

                FROM Patienten p
                LEFT JOIN AfdelingenVoorPatient ap
                    ON p.rijksregisterNr = ap.RijksregisterNr
                WHERE p.RijksregisterNr = @RijksregisterNr";

                using SqlCommand command = new(sql, connection);

                command.Parameters.AddWithValue("@RijksregisterNr", rijksregisterNr);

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




    

        public void InsertPatient(string rijksregisterNr, string Voornaam, string Naam)
        {
            const string insertSql = "INSERT INTO dbo.Patienten (rijksregisterNr, Voornaam, Naam) VALUES (@rijksregisterNr, @Voornaam, @Naam);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@rijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    insertCommand.Parameters.Add("@Voornaam", SqlDbType.VarChar).Value = Voornaam;
                    insertCommand.Parameters.Add("@Naam", SqlDbType.VarChar).Value = Naam;

                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Patiënt {Naam}, {Voornaam} toegevoegd.");
                }
            }
        }

        

        public void InsertAfdelingenVoorPatient(string rijksregisterNr, string afdelingCode)
        {
            const string insertSql = "INSERT INTO dbo.AfdelingenVoorPatient (RijksregisterNr, AfdelingCode) VALUES (@RijksregisterNr, @AfdelingCode);";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    insertCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    int rowsAffected = insertCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afdeling {afdelingCode} voor Patiënt met rijksregisterNr {rijksregisterNr} toegevoegd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }
        }

        public void UpdatePatient(string rijksregisterNr)
        {
            const string updateSql = "UPDATE dbo.Patienten SET Voornaam = @Voornaam, Naam = @Naam WHERE RijksregisterNr = @RijksregisterNr;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Patiënt met rijksregisterNr {rijksregisterNr} geüpdatet.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }
        }
        
        public void DeletePatient(string rijksregisterNr)
        {
            const string deleteSql = "DELETE FROM dbo.Patienten WHERE RijksregisterNr = @RijksregisterNr;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Patiënt met rijksregisterNr {rijksregisterNr} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }
        }

        public void DeleteAfdelingenVoorPatient(string rijksregisterNr, string afdelingCode)
        {
            const string deleteSql = "DELETE FROM dbo.AfdelingenVoorPatient WHERE RijksregisterNr = @RijksregisterNr AND AfdelingCode = @AfdelingCode;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    deleteCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afdeling {afdelingCode} voor Patiënt met rijksregisterNr {rijksregisterNr} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen patiënt gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }
        }

        public void PrintPatient(Patient patient)
        {
            const string queryString = "SELECT RijksregisterNr, Voornaam, Naam FROM dbo.Patienten ORDER BY Naam DESC;";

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
                            Console.WriteLine($"{reader["RijksregisterNr"]}\t{reader["Voornaam"]}\t{reader["Naam"]}");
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
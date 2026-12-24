using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Text;
using Zorgcentrum.domein;

namespace infrastructuur
{

    public interface IArtsRepository
    {
    }
    public class ArtsRepository : IArtsRepository
    {
        private string _connectionString;

        public IReadOnlyCollection<Arts> GetAll()
        {
            throw new NotImplementedException();
        }

        public Arts? GetById(string rijksregisternummer)
        {
            throw new NotImplementedException();
        }
        public void InsertArts(string rijksregisternummer, string Voornaam, string Naam, string RIZIV, string Specialisatie)
        {

            const string insertSql = "INSERT INTO dbo.Arts (rijksregisternummer, Voornaam, Naam, RIZIV, Specialisatie) VALUES (@rijksregisternummer, @Voornaam, @Naam, @RIZIV, @Specialisatie);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    insertCommand.Parameters.Add("@Voornaam", SqlDbType.VarChar).Value = Voornaam;
                    insertCommand.Parameters.Add("@Naam", SqlDbType.VarChar).Value = Naam;
                    insertCommand.Parameters.Add("@RIZIV", SqlDbType.VarChar).Value = RIZIV;
                    insertCommand.Parameters.Add("@Specialisatie", SqlDbType.VarChar).Value = Specialisatie;

                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Arts {rijksregisternummer}, {Voornaam}, {Naam}, {RIZIV}, {Specialisatie} toegevoegd.");
                }
            }



        }


        public void InsertAfdelingenVoorArts(string rijksregisternummer, string afdelingCode)
        {
            const string insertSql = "INSERT INTO dbo.AfdelingenVoorArts (Rijksregisternummer, AfdelingCode) VALUES (@Rijksregisternummer, @AfdelingCode);";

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
                        Console.WriteLine($"Afdeling {afdelingCode} voor Arts met rijksregisternummer {rijksregisternummer} toegevoegd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }


        }


        public void UpdateArts(string rijksregisternummer)
        {
            const string updateSql = "UPDATE dbo.Arts SET Voornaam = @Voornaam, Naam = @Naam , RIZIV = @RIZIV, Specialisatie = @Specialisatie WHERE Rijksregisternummer = @Rijksregisternummer;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Arts met rijksregisternummer {rijksregisternummer} geüpdatet.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }
        }


        public void DeleteArts(string rijksregisternummer)
        {
            const string deleteSql = "DELETE FROM dbo.Artsen WHERE Rijksregisternummer = @Rijksregisternummer;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@Rijksregisternummer", SqlDbType.VarChar).Value = rijksregisternummer;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Arts met rijksregisternummer {rijksregisternummer} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisternummer {rijksregisternummer}.");
                    }
                }
            }

        }

        public void DeleteAfdelingenVoorArts(string rijksregisternummer, string afdelingCode)
        {
            const string deleteSql = "DELETE FROM dbo.AfdelingenVoorArts WHERE Rijksregisternummer = @Rijksregisternummer AND AfdelingCode = @AfdelingCode;";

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



        public void PrintArts(Arts arts)
        {
            const string queryString = "SELECT Rijksregisternummer, Voornaam, Naam, RIZIV, Specialisatie FROM dbo.Artsen ORDER BY Naam DESC;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(queryString, connection))
            {
                connection.Open();
                Console.WriteLine("Artsen ophalen...");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["Rijksregisternummer"]}\t{reader["Voornaam"]}\t{reader["Naam"]}\t{reader["RIZIV"]}\t{reader["Specialisatie"]}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geen arts gevonden.");
                    }
                }
            }
        }
    }
}

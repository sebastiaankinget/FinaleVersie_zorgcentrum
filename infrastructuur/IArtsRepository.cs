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

        public Arts? GetById(string rijksregisterNr)
        {
            throw new NotImplementedException();
        }
        public void InsertArts(string rijksregisterNr, string Voornaam, string Naam, string RIZIV, string Specialisatie)
        {

            const string insertSql = "INSERT INTO dbo.Arts (rijksregisterNr, Voornaam, Naam, RIZIV, Specialisatie) VALUES (@rijksregisterNr, @Voornaam, @Naam, @RIZIV, @Specialisatie);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@rijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    insertCommand.Parameters.Add("@Voornaam", SqlDbType.VarChar).Value = Voornaam;
                    insertCommand.Parameters.Add("@Naam", SqlDbType.VarChar).Value = Naam;
                    insertCommand.Parameters.Add("@RIZIV", SqlDbType.VarChar).Value = RIZIV;
                    insertCommand.Parameters.Add("@Specialisatie", SqlDbType.VarChar).Value = Specialisatie;

                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Arts {rijksregisterNr}, {Voornaam}, {Naam}, {RIZIV}, {Specialisatie} toegevoegd.");
                }
            }



        }


        public void InsertAfdelingenVoorArts(string rijksregisterNr, string afdelingCode)
        {
            const string insertSql = "INSERT INTO dbo.AfdelingenVoorArts (RijksregisterNr, AfdelingCode) VALUES (@RijksregisterNr, @AfdelingCode);";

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
                        Console.WriteLine($"Afdeling {afdelingCode} voor Arts met rijksregisterNr {rijksregisterNr} toegevoegd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }


        }


        public void UpdateArts(string rijksregisterNr)
        {
            const string updateSql = "UPDATE dbo.Arts SET Voornaam = @Voornaam, Naam = @Naam , RIZIV = @RIZIV, Specialisatie = @Specialisatie WHERE RijksregisterNr = @RijksregisterNr;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Arts met rijksregisterNr {rijksregisterNr} geüpdatet.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }
        }


        public void DeleteArts(string rijksregisterNr)
        {
            const string deleteSql = "DELETE FROM dbo.Artsen WHERE RijksregisterNr = @RijksregisterNr;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@RijksregisterNr", SqlDbType.VarChar).Value = rijksregisterNr;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Arts met rijksregisterNr {rijksregisterNr} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen arts gevonden met rijksregisterNr {rijksregisterNr}.");
                    }
                }
            }

        }

        public void DeleteAfdelingenVoorArts(string rijksregisterNr, string afdelingCode)
        {
            const string deleteSql = "DELETE FROM dbo.AfdelingenVoorArts WHERE RijksregisterNr = @RijksregisterNr AND AfdelingCode = @AfdelingCode;";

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



        public void PrintArts(Arts arts)
        {
            const string queryString = "SELECT RijksregisterNr, Voornaam, Naam, RIZIV, Specialisatie FROM dbo.Artsen ORDER BY Naam DESC;";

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
                            Console.WriteLine($"{reader["RijksregisterNr"]}\t{reader["Voornaam"]}\t{reader["Naam"]}\t{reader["RIZIV"]}\t{reader["Specialisatie"]}");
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

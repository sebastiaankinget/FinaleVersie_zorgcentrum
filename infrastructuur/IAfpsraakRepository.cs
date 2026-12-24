using System;
using System.Collections.Generic;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Text;
using Zorgcentrum.domein;

namespace infrastructuur
{

    public interface IAfspraakRepository
    {
    }
    public class AfspraakRepository : IAfspraakRepository
    {
        private string _connectionString;

        public IReadOnlyCollection<Afspraak> GetAll()
        {
            throw new NotImplementedException();
        }

        public Afspraak? GetById(string rijksregisternummer)
        {
            throw new NotImplementedException();
        }
        public void InsertAfspraak(int afspraakId, string type, DateTime datuumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {

            const string insertSql = "INSERT INTO dbo.Afspraak (AfspraakId, Type, Datuumtijdstart, DuurMin, RijksregisterNrPatient, RijksregisterNrArts, AfdelingCode, Extra1, Extra2) VALUES (@AfspraakId, @Type, @Datuumtijdstart, @DuurMin, @RijksregisterNrPatient, @RijksregisterNrArts, @AfdelingCode, @Extra1, @Extra2);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@AfspraakId", SqlDbType.Int).Value = afspraakId;
                    insertCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = type;
                    insertCommand.Parameters.Add("@Datuumtijdstart", SqlDbType.DateTime).Value = datuumtijdstart;
                    insertCommand.Parameters.Add("@DuurMin", SqlDbType.Int).Value = duurMin;
                    insertCommand.Parameters.Add("@RijksregisterNrPatient", SqlDbType.VarChar).Value = rijksregisterNrPatient;
                    insertCommand.Parameters.Add("@RijksregisterNrArts", SqlDbType.VarChar).Value = rijksregisterNrArts;
                    insertCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    insertCommand.Parameters.Add("@Extra1", SqlDbType.VarChar).Value = extra1;
                    insertCommand.Parameters.Add("@Extra2", SqlDbType.VarChar).Value = extra2;

    
                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Afspraak {afspraakId}, {type}, {datuumtijdstart}, {duurMin}, {rijksregisterNrPatient}, {rijksregisterNrArts}, {afdelingCode}, {extra1}, {extra2} toegevoegd.");
                }
            }



        }


      


        public void UpdateAfspraak(int AfspraakId)
        {
            const string updateSql = "UPDATE dbo.Afspraak SET Type = @Type, Datuumtijdstart = @Datuumtijdstart, DuurMin = @DuurMin, RijksregisterNrPatient = @RijksregisterNrPatient, RijksregisterNrArts = @RijksregisterNrArts, AfdelingCode = @AfdelingCode, Extra1 = @Extra1, Extra2 = @Extra2 WHERE AfspraakId = @AfspraakId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand updateCommand = new SqlCommand(updateSql, connection))
                {
                    updateCommand.Parameters.Add("@AfspraakId", SqlDbType.VarChar).Value = AfspraakId;
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afspraak met id {AfspraakId} geüpdatet.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen afspraak gevonden met id {AfspraakId}.");
                    }
                }
            }
        }


        public void DeleteAfspraak(int AfspraakId)
        {
            const string deleteSql = "DELETE FROM dbo.Afspraak WHERE AfspraakId = @AfspraakId;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlCommand deleteCommand = new SqlCommand(deleteSql, connection))
                {
                    deleteCommand.Parameters.Add("@AfspraakId", SqlDbType.Int).Value = AfspraakId;
                    int rowsAffected = deleteCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine($"Afspraak met id {AfspraakId} verwijderd.");
                    }
                    else
                    {
                        Console.WriteLine($"Geen afspraak gevonden met id {AfspraakId}.");
                    }
                }
            }

        }




        



        public void PrintAfspraak(Afspraak afspraak)
        {
            const string queryString = "SELECT AfspraakId, Type, Datuumtijdstart, DuurMin, RijksregisterNrPatient, RijksregisterNrArts, AfdelingCode, Extra1, Extra2 FROM dbo.Afspraak ORDER BY Naam DESC;";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(queryString, connection))
            {
                connection.Open();
                Console.WriteLine("Afspraken ophalen...");

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["AfspraakId"]}\t{reader["Type"]}\t{reader["Datuumtijdstart"]}\t{reader["DuurMin"]}\t{reader["RijksregisterNrPatient"]}\t{reader["RijksregisterNrArts"]}\t{reader["AfdelingCode"]}\t{reader["Extra1"]}\t{reader["Extra2"]}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geen afspraak gevonden.");
                    }
                }
            }
        }
    }
}

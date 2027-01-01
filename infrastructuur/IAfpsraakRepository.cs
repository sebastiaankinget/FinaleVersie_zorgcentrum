//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using Zorgcentrum.BuildingBlocks;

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

        public Afspraak? GetById(string rijksregisterNr)
        {
            throw new NotImplementedException();
        }
        public void InsertAfspraak(int afspraakId, string type, DateTime datumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {

            const string insertSql = "INSERT INTO dbo.Afspraak (AfspraakId, Type, Datumtijdstart, DuurMin, RijksregisterNrPatient, RijksregisterNrArts, AfdelingCode, Extra1, Extra2) VALUES (@AfspraakId, @Type, @Datumtijdstart, @DuurMin, @RijksregisterNrPatient, @RijksregisterNrArts, @AfdelingCode, @Extra1, @Extra2);";

            string defConnectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(defConnectionString))
            {
                connection.Open();
                using (SqlCommand insertCommand = new SqlCommand(insertSql, connection))
                {
                    insertCommand.Parameters.Add("@AfspraakId", SqlDbType.Int).Value = afspraakId;
                    insertCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = type;
                    insertCommand.Parameters.Add("@Datumtijdstart", SqlDbType.DateTime).Value = datumtijdstart;
                    insertCommand.Parameters.Add("@DuurMin", SqlDbType.Int).Value = duurMin;
                    insertCommand.Parameters.Add("@RijksregisterNrPatient", SqlDbType.VarChar).Value = rijksregisterNrPatient;
                    insertCommand.Parameters.Add("@RijksregisterNrArts", SqlDbType.VarChar).Value = rijksregisterNrArts;
                    insertCommand.Parameters.Add("@AfdelingCode", SqlDbType.VarChar).Value = afdelingCode;
                    insertCommand.Parameters.Add("@Extra1", SqlDbType.VarChar).Value = extra1;
                    insertCommand.Parameters.Add("@Extra2", SqlDbType.VarChar).Value = extra2;


                    insertCommand.ExecuteNonQuery();

                    Console.WriteLine($"Afspraak {afspraakId}, {type}, {datumtijdstart}, {duurMin}, {rijksregisterNrPatient}, {rijksregisterNrArts}, {afdelingCode}, {extra1}, {extra2} toegevoegd.");
                }
            }



        }





        public void UpdateAfspraak(int AfspraakId)
        {
            const string updateSql = "UPDATE dbo.Afspraak SET Type = @Type, Datumtijdstart = @Datumtijdstart, DuurMin = @DuurMin, RijksregisterNrPatient = @RijksregisterNrPatient, RijksregisterNrArts = @RijksregisterNrArts, AfdelingCode = @AfdelingCode, Extra1 = @Extra1, Extra2 = @Extra2 WHERE AfspraakId = @AfspraakId;";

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
            const string queryString = "SELECT AfspraakId, Type, Datumtijdstart, DuurMin, RijksregisterNrPatient, RijksregisterNrArts, AfdelingCode, Extra1, Extra2 FROM dbo.Afspraak ORDER BY Naam DESC;";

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
                            Console.WriteLine($"{reader["AfspraakId"]}\t{reader["Type"]}\t{reader["Datumtijdstart"]}\t{reader["DuurMin"]}\t{reader["RijksregisterNrPatient"]}\t{reader["RijksregisterNrArts"]}\t{reader["AfdelingCode"]}\t{reader["Extra1"]}\t{reader["Extra2"]}");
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
  //  public interface IAfsprakenRepository
  //  {
  //  }
    public class AfsprakenRepository : IAfsprakenRepository
    {
        private string _connectionString;

        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB; Initial Catalog=Zorgcentrum; Integrated Security=True";

        public Result<IReadOnlyCollection<Afspraak>> GetAfspraken()
        {
            _connectionString = connectionString;

            var afspraken = new List<Afspraak>();
            //var readAfpraakId = new int();

            const string queryString = "SELECT AfspraakId, Type, Datumtijdstart, DuurMin, RijksregisterNrPatient, RijksregisterNrArts, AfdelingCode, Extra1, Extra2 FROM dbo.Afspraken ORDER BY AfspraakId;";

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

                            afspraken.Add(new Afspraak
                            {
                                Afspraakid = reader.GetInt32(0),
                                Type = reader.GetString(1),
                                Datumtijdstart = reader.GetDateTime(2),
                                DuurMin = reader.GetInt32(3),
                                // DuurMin = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                                RijksregisterNrPatient = reader.GetString(4),
                                RijksregisterNrArts = reader.GetString(5),
                                AfdelingCode = reader.GetString(6),
                         
                                Extra1 = reader.IsDBNull(7) ? null : reader.GetString(7),
                                Extra2 = reader.IsDBNull(8) ? null : reader.GetString(8)
                            });


                            Console.Write("teste");
                     
                        }
                    }
                    else
                    {
                        Console.WriteLine("Geen afspraken gevonden.");
                    }
                }
                
            }
            var errors = new List<Error>();


            if (afspraken == null) {

                errors.Add(Error.Create("Afdelingen mogen niet leeg zijn."));
            }

            return Result<IReadOnlyCollection<Afspraak>>.Success((IReadOnlyCollection<Afspraak>)afspraken);
               

        }

    }
}
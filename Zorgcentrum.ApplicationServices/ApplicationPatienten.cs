using infrastructuur;
using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zorgcentrum.ApplicationServices.Dtos;
using Zorgcentrum.ApplicationServices.Interfaces;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using Zorgcentrum.infrastructuur;

/*
namespace Zorgcentrum.ApplicationServices
{
    public class ApplicationPatienten
    {

        private IPatientRepository _patientRepo;


        public ApplicationPatienten(IPatientRepository patientRepo)
        {
            _patientRepo = patientRepo;
        }
       

        public Result CreatePatient(string rijksregisternummer, string naam, string voornaam, string[] afdelingen)
        {
            try
            {
                _patientRepo.InsertPatient(rijksregisternummer, naam, voornaam);
                foreach (var afdeling in afdelingen)
                {
                    _patientRepo.InsertAfdelingenVoorPatient(rijksregisternummer, afdeling);
                }
                return Result.Ok();
            }
            catch (Exception ex)
            {
                return Result.Fail(new Error($"Fout bij het aanmaken van de patiënt: {ex.Message}"));
            }
        }

        public static void RunPatiënten()
        {
            string filePath = "C:\\Users\\Sebas\\source\\repos\\Solution1\\infrastructuur\\Patienten.csv";
       

            List<Patient> patiënten = LoadCsvPatiënten(filePath);

         
            foreach (var persoon in patiënten)
            {

                infrastructuur.infrastructuur.DatabaseActions.InsertPatient(persoon.Rijksregisternummer, persoon.Naam, persoon.Voornaam);


                Console.Write($"{persoon.Rijksregisternummer} - {persoon.Naam} - {persoon.Voornaam} - " +
                         $"- ");


                foreach (var afdeling in persoon.Afdelingen)

                {
                    Console.Write(afdeling); Console.Write(" ");
                    string afdelingAsString = afdeling.ToString();
                    infrastructuur.infrastructuur.DatabaseActions.InsertAfdelingenVoorPatient(persoon.Rijksregisternummer   , afdelingAsString);
                    
                }
                Console.WriteLine();

            
            }


            static List<Patient> LoadCsvPatiënten(string path)
            {
                var result = new List<Patient>();

                if (!File.Exists(path))
                    throw new FileNotFoundException("CSV file not found.", path);

                using (var reader = new StreamReader(path))
                {
                    bool isHeader = true;
                    while (!reader.EndOfStream)
                    {

                       
                        var line = reader.ReadLine();

                        if (line != "Rijksregisternummer;Naam;Voornaam;Afdelingen")
                        {



                            var values = line.Split(';');



                            result.Add(new Patient(
                                values[0], // rijksregisternummer
                                values[1], // naam
                                values[2], // voornaam
                                values[3].Trim('{').Trim('}').Split(',').ToArray()   // afdelingen (empty array as placeholder)

                        ));
                        }
                    }
                }

                return result;
            }
        }

    
    }
}
*/
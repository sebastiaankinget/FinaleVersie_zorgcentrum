using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zorgcentrum.domein;
using Zorgcentrum.infrastructuur;


namespace Zorgcentrum.ApplicationServices
{
    public class ApplicationPatienten
    {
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

                        if (line != "RijksregisterNr;Naam;Voornaam;Afdelingen")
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

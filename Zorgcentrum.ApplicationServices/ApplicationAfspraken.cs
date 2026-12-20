using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zorgcentrum.domein;
using Zorgcentrum.infrastructuur;

namespace Zorgcentrum.ApplicationServices
{
    public class ApplicationAfspraken
    {
        public static void RunAfspraken()
        {
            string filePath = @"C:\Users\Sebas\source\repos\Solution1\infrastructuur\Afspraken.csv";
            

            List<Afspraak> afspraken = LoadCsvAfspraken(filePath);

            foreach (var afspraak in afspraken)
            {

                infrastructuur.infrastructuur.DatabaseActions.InsertAfspraak(afspraak.Afspraakid, afspraak.Type, afspraak.Datuumtijdstart, afspraak.DuurMin, 
                    afspraak.RijksregisterNrPatient, afspraak.RijksregisterNrArts, afspraak.AfdelingCode, afspraak.Extra1, afspraak.Extra2);


                Console.WriteLine($"{afspraak.Afspraakid} - {afspraak.Type} - {afspraak.Datuumtijdstart} - " +
                        $"{afspraak.DuurMin} - {afspraak.RijksregisterNrPatient} - {afspraak.RijksregisterNrArts} - {afspraak.AfdelingCode} - {afspraak.Extra1} - {afspraak.Extra2}");


            }


            static List<Afspraak> LoadCsvAfspraken(string path)
            {
                var result = new List<Afspraak>();

                if (!File.Exists(path))
                    throw new FileNotFoundException("CSV file not found.", path);

                using (var reader = new StreamReader(path))
                {
                    bool isHeader = true;
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                            continue; // Skip empty lines

                        // Skip header row
                        if (isHeader)
                        {
                            isHeader = false;
                            continue;
                        }

                        // Split by comma (basic CSV parsing)
                        var values = line.Split(';');

                        int typeid;

                        string typesoort;

                        if (values[1] == "CONSULTATIE")
                        {
                            typeid = 1;
                        }
                        else
                            if (values[1] == "OPERATIE")
                            {
                                typeid = 2;
                            }
                            else {
                                typeid = 3;
                            }

                       

                        // Map to class with validation
                        if (values.Length < 8)
                        {
                            result.Add(new Afspraak(
                             int.Parse(values[0]), // Afspraakid
                             values[1], // Type
                             DateTime.Parse(values[2]), // Datuumtijdstart
                             int.Parse(values[3]), // DuurMin
                             values[4], // RijksregisterNrPatient
                             values[5], // RijksregisterNrArts
                             values[6],// AfdelingCode
                                null,
                           null
                              ));


                        }
                        else if (values.Length < 9)
                        {
                            result.Add(new Afspraak(
                             int.Parse(values[0]), // Afspraakid
                             values[1], // Type: CONSULTATIE, OPERATIE, CONTROLE
                             DateTime.Parse(values[2]), // Datuumtijdstart
                             int.Parse(values[3]), // DuurMin
                             values[4], // RijksregisterNrPatient
                             values[5], // RijksregisterNrArts
                             values[6],// AfdelingCode
                             values[7],// Extra1
                           null
                              ));

                        }

                        else
                        {
                            result.Add(new Afspraak(
                                    int.Parse(values[0]), // Afspraakid
                                    values[1], // Type
                                    DateTime.Parse(values[2]), // Datuumtijdstart
                                    int.Parse(values[3]), // DuurMin
                                    values[4], // RijksregisterNrPatient
                                    values[5], // RijksregisterNrArts
                                    values[6], // AfdelingCode
                                    values[7], // Extra1
                                    values[8] // Extra2




                                ));
                        }
                    }
                }

                return result;
            }
        }


    }
}

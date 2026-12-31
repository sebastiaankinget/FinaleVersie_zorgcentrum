using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Zorgcentrum.domein;
using System.Collections.Generic;


namespace Zorgcentrum.Domein.sln
{
 /*   public class DataAccess
    {
        Random rnd = new Random();
        int[] afspraakids = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        string[] types = new string[] { "Consult", "Controle", "Operatie", "Consult", "Controle", "Operatie", "Consult", "Controle", "Operatie", "Operatie" };

        DateTime[] dates = new DateTime[] { new DateTime(2023, 1, 1), new DateTime(2023, 1, 2), new DateTime(2023, 1, 3), new DateTime(2023, 1, 4), new DateTime(2023, 1, 5), new DateTime(2023, 1, 6), new DateTime(2023, 1, 7), new DateTime(2023, 1, 8), new DateTime(2023, 1, 9), new DateTime(2023, 1, 10) };
        int[] duurmins = new int[] { 30, 60, 90, 30, 60, 90, 30, 60, 90, 30 };
        string[] rijksregisterNrPatients = new string[] { "12345678901", "23456789012", "34567890123", "45678901234", "56789012345", "67890123456", "78901234567", "89012345678", "90123456789", "01234567890" };
        string[] rijksregisterNrArts = new string[] { "12345678901", "23456789012", "34567890123", "45678901234", "56789012345", "67890123456", "78901234567", "89012345678", "90123456789", "01234567890" };


        string[] afdelingCodes = new string[] { "A1", "B2", "C3", "D4", "E5", "F6", "G7", "H8", "I9", "J10" };

        string[] extra1 = new string[] { "Extra1", "Extra2", "Extra3", "Extra4", "Extra5", "Extra6", "Extra7", "Extra8", "Extra9", "Extra10" };

        string[] extra2 = new string[] { "ExtraA", "ExtraB", "ExtraC", "ExtraD", "ExtraE", "ExtraF", "ExtraG", "ExtraH", "ExtraI", "ExtraJ" };

        int i;


        public List<Afspraak> GetAfspraken(int total = 10)
        {

            List<Afspraak> afspraken = new List<Afspraak>();
        


            for ( i = 0; i < total; i++)
            {

                afspraken.Add(GetAfspraak(i));
               

            }
            return afspraken;

        }

        public Afspraak GetAfspraak (int i) => new Afspraak
        {
            Afspraakid = afspraakids[i],
            Type = types[i],
            Datumtijdstart = dates[i],
            DuurMin = duurmins[i],
            RijksregisterNrPatient = rijksregisterNrPatients[i],
            RijksregisterNrArts = rijksregisterNrArts[i],
            AfdelingCode = afdelingCodes[i],
            Extra1 = extra1[i],
            Extra2 = extra2[i]
        };

        Afspraak(int afspraakid, string type, DateTime datumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts, string afdelingCode, string extra1, string extra2);
     
    }
 */
}
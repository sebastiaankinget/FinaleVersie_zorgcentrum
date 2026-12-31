
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Zorgcentrum.domein
{
    public class Patient : Persoon
    {
        public interface IPatientRepositoryReadOnly
        {
            // Read operaties
            Patient? GetByRijksregisterNr(string rijksregisterNr);

            IReadOnlyCollection<Patient> GetAll();
        }

        public interface IPatientRepository : IPatientRepositoryReadOnly
        {
            // CRUD operaties
            void InsertPatient(string rijksregisterNr, string voornaam, string naam);

            void InsertAfdelingenVoorPatient(string rijksregisterNr, string afdelingCode);

            void UpdatePatient(Patient patient);
            
            void DeletePatient(string rijksregisterNr);

            void DeleteAfdelingenVoorPatient(string rijksregisterNr, string afdelingCode);

            void PrintPatienten(Patient patient);
        }
        private string[] _afdelingen;

        public Array Afdelingen
        {
            get => _afdelingen;

            init { _afdelingen = (string[])value; }

        }



        public Patient(string rijksregisterNr, string naam, string voornaam, string[] afdelingen) : base(rijksregisterNr, naam, voornaam)
        {
            Afdelingen = afdelingen;
        }



    }
}

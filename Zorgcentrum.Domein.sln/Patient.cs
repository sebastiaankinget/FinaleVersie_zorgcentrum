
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
            Patient? GetByRijksregisternummer(string rijksregisternummer);

            IReadOnlyCollection<Patient> GetAll();
        }

        public interface IPatientRepository : IPatientRepositoryReadOnly
        {
            // CRUD operaties
            void InsertPatient(string rijksregisternummer, string voornaam, string naam);

            void InsertAfdelingenVoorPatient(string rijksregisternummer, string afdelingCode);

            void UpdatePatient(Patient patient);
            
            void DeletePatient(string rijksregisternummer);

            void DeleteAfdelingenVoorPatient(string rijksregisternummer, string afdelingCode);

            void PrintPatienten(Patient patient);
        }
        private string[] _afdelingen;

        public Array Afdelingen
        {
            get => _afdelingen;

            init { _afdelingen = (string[])value; }

        }



        public Patient(string rijksregisternummer, string naam, string voornaam, string[] afdelingen) : base(rijksregisternummer, naam, voornaam)
        {
            Afdelingen = afdelingen;
        }



    }
}

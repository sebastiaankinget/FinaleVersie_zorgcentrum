using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Zorgcentrum.domein.Patient;
using Error = Zorgcentrum.BuildingBlocks.Result.Error;

namespace Zorgcentrum.domein
{
    public class Afspraak
    {

        public interface IAfspraakRepositoryReadOnly
        {
            // Read operaties
            Afspraak? GetById(int afspraakid);

            IReadOnlyCollection<Afspraak> GetAll();
        }


        public interface IAfspraakRepository : IAfspraakRepositoryReadOnly
        {
            // CRUD operaties
            void InsertAfspraak(int afspraakid, string type, DateTime datuumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
                string afdelingCode, string extra1, string extra2);

            void UpdateAfspraak(Afspraak afspraak);

            void DeleteAfspraak(int afspraakid);


            void PrintAfspraak(Afspraak afspraak);
        }
        private int _afspraakid;

        public int Afspraakid
        {
            get => _afspraakid; init
            {
                _afspraakid = value;
            }
        }


        private string _type;
        public string Type
        {
            get => _type;
            init
            {
                _type = value;
            }
        }
        private int _duurMin;

        public int DuurMin
        {
            get => _duurMin; init
            {
                _duurMin = value;
            }
        }

        private string _rijksregisterNrPatient;

        public string RijksregisterNrPatient
        {
            get => _rijksregisterNrPatient; init
            {
                _rijksregisterNrPatient = value;
            }
        }
        private string _rijksregisterNrArts;

        public string RijksregisterNrArts
        {
            get => _rijksregisterNrArts; init
            {
                _rijksregisterNrArts = value;
            }
        }
        private string _afdelingCode;

        public string AfdelingCode
        {
            get => _afdelingCode; init
            {
                _afdelingCode = value;
            }
        }
        private string _extra1;
        public string Extra1
        {
            get => _extra1; init
            {
                _extra1 = value;
            }
        }
        private string _extra2;
        public string Extra2
        {
            get => _extra2; init
            {
                _extra2 = value;
            }
        }


        private DateTime _datuumtijdstart;

        public DateTime Datuumtijdstart
        {

            get => _datuumtijdstart;
            init
            {
                _datuumtijdstart = value;
            }
        }


        public Afspraak(int afspraakid, string type, DateTime datuumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {
            Afspraakid = afspraakid;
            Type = type;
            Datuumtijdstart = datuumtijdstart;
            DuurMin = duurMin;
            RijksregisterNrPatient = rijksregisterNrPatient;
            RijksregisterNrArts = rijksregisterNrArts;
            AfdelingCode = afdelingCode;
            Extra1 = extra1;

            Extra2 = extra2;
        }

        
        public static Result<Afspraak> Create(int afspraakid, string type, DateTime datuumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {

            var errors = new List<Error>();


            //Een Controle-afspraak verwijst verplicht naar exact één eerdere afspraak

            if (errors.Any())
            {
                return Result<Afspraak>.Failure(errors);
            }

            return Result<Afspraak>.Success(new Afspraak(afspraakid, type, datuumtijdstart, duurMin, rijksregisterNrPatient, rijksregisterNrArts, afdelingCode, extra1, extra2));


        }



    }
    public interface IAfsprakenRepository
    {
        Result<Afspraak> GetAfspraken();
    }
}

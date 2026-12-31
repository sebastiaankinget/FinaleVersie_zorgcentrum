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

        /* 
           */
        private int _afspraakid;

        public int Afspraakid
        {
            get => _afspraakid; 
            set
            {
                _afspraakid = value;
            }
        }


        private string _type;
        public string Type
        {
            get => _type;
            set
            {
                _type = value;
            }
        }
        private int _duurMin;

        public int DuurMin
        {
            get => _duurMin; 
            set
            {
                _duurMin = value;
            }
        }

        private string _rijksregisterNrPatient;

        public string RijksregisterNrPatient
        {
            get => _rijksregisterNrPatient; 
            set
            {
                _rijksregisterNrPatient = value;
            }
        }
        private string _rijksregisterNrArts;

        public string RijksregisterNrArts
        {
            get => _rijksregisterNrArts; 
            set
            {
                _rijksregisterNrArts = value;
            }
        }
        private string _afdelingCode;

        public string AfdelingCode
        {
            get => _afdelingCode; 
            set
            {
                _afdelingCode = value;
            }
        }
        private string _extra1;
        public string Extra1
        {
            get => _extra1; 
            set
            {
                _extra1 = value;
            }
        }
        private string _extra2;
        public string Extra2
        {
            get => _extra2; 
            set
            {
                _extra2 = value;
            }
        }


        private DateTime _datumtijdstart;

        public DateTime Datumtijdstart
        {

            get => _datumtijdstart;
            init
            {
                _datumtijdstart = value;
            }
        }


        // Parameterloze constructor (vereist voor object initializer)
        public Afspraak() { }

        public Afspraak(int afspraakid, string type, DateTime datumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {
            Afspraakid = afspraakid;
            Type = type;
            Datumtijdstart = datumtijdstart;
            DuurMin = duurMin;
            RijksregisterNrPatient = rijksregisterNrPatient;
            RijksregisterNrArts = rijksregisterNrArts;
            AfdelingCode = afdelingCode;
            Extra1 = extra1;

            Extra2 = extra2;
        }

        
        public static Result<Afspraak> Create(int afspraakid, string type, DateTime datumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2)
        {

            var errors = new List<Error>();


            //Een Controle-afspraak verwijst verplicht naar exact één eerdere afspraak

            if (errors.Any())
            {
                return Result<Afspraak>.Failure(errors);
            }

            return Result<Afspraak>.Success(new Afspraak(afspraakid, type, datumtijdstart, duurMin, rijksregisterNrPatient, rijksregisterNrArts, afdelingCode, extra1, extra2));


        }



    }

    public interface IAfspraakRepositoryReadOnly
    {
        // Read operaties
        Afspraak? GetById(int afspraakid);

        IReadOnlyCollection<Afspraak> GetAll();
    }

    public interface IAfspraakRepository : IAfspraakRepositoryReadOnly
    {
        // CRUD operaties
        void InsertAfspraak(int afspraakid, string type, DateTime datumtijdstart, int duurMin, string rijksregisterNrPatient, string rijksregisterNrArts,
            string afdelingCode, string extra1, string extra2);

        void UpdateAfspraak(Afspraak afspraak);

        void DeleteAfspraak(int afspraakid);


        void PrintAfspraak(Afspraak afspraak);
    }

    public interface IAfsprakenRepository
    {
        // TODO: meerdere afspraken Result<Afspraak> GetAfspraken();
        Result<IReadOnlyCollection<Afspraak>> GetAfspraken();
    }
}

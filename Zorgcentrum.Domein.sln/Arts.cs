using NUnit.Framework.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using static Zorgcentrum.domein.Patient;
namespace Zorgcentrum.domein
{
    public class Arts : Persoon
    {

        public interface IArtsRepositoryReadOnly
        {
            // Read operaties
            Arts? GetById(string rijksregisterNr);

            IReadOnlyCollection<Arts> GetAll();
        }


        public interface IArtsRepository : IArtsRepositoryReadOnly
        {
            // CRUD operaties
            void InsertArts(string rijksregisterNr, string Voornaam, string Naam, string RIZIV, string Specialisatie);

            void InsertAfdelingenVoorArts(string rijksregisterNr, string afdelingCode);

            void UpdateArts(Arts arts);

            void DeleteArts(string rijksregisterNr);

            void DeleteAfdelingenVoorArts(string rijksregisterNr, string afdelingCode);

            void PrintArts(Arts arts);
        }
        private string[] _afdelingen;

        public Array Afdelingen
        {
            get => _afdelingen;

            init { _afdelingen = (string[])value; }

        }

        private string _RIZIV;
        public string RIZIV
        {
            get => _RIZIV;
            init
            {
                _RIZIV = value;
            }
        }

        private string _specialisatie;
        public string Specialisatie
        {
            get => _specialisatie;
            init
            {


                _specialisatie = value;
            }
        }

        public Arts(string rijksregisterNr, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen) : base(rijksregisterNr, naam, voornaam)
        {
            Afdelingen = afdelingen;
            RIZIV = rIZIV;
            Specialisatie = specialisatie;
        }

     
        public static Result<Arts> Create(string rijksregisterNr, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen)
        {

            //maak argument exception afdeling != null en geen duplicaten

            var errors = new List<Error>();


            string rijkregisternummereerste9 = "";

            for (int i = 0; i < 12; i++)
            {
                if (char.IsDigit(rijksregisterNr[i]))
                {
                    rijkregisternummereerste9 += rijksregisterNr[i];
                }
            }

            long rijkregisternummereerste9GedeeldDoor97 = long.Parse(rijkregisternummereerste9) / 97;

            long rijkregisternummereerste9VermenigvuldigdDoor97 = rijkregisternummereerste9GedeeldDoor97 * 97;

            long module97 = long.Parse(rijkregisternummereerste9) - rijkregisternummereerste9VermenigvuldigdDoor97;

            long checkdigit = 97 - module97;


            string rijkregisternummereerste9Plus2 = "2" + rijkregisternummereerste9;

            rijkregisternummereerste9GedeeldDoor97 = long.Parse(rijkregisternummereerste9Plus2) / 97;

            rijkregisternummereerste9VermenigvuldigdDoor97 = rijkregisternummereerste9GedeeldDoor97 * 97;

            module97 = long.Parse(rijkregisternummereerste9Plus2) - rijkregisternummereerste9VermenigvuldigdDoor97;

            long checkdigit2000 = 97 - module97;


            string checkdigitstring = "";
            string checkdigitstring2000 = "";


            if (checkdigit.ToString().Length == 1 || checkdigit2000.ToString().Length == 1)
            {

                if (checkdigit.ToString().Length == 1)
                {
                    checkdigitstring = "0" + checkdigit.ToString();
                }

                if (checkdigit2000.ToString().Length == 1)
                {
                    checkdigitstring2000 = "0" + checkdigit2000.ToString();
                }


                if (checkdigitstring != rijksregisterNr.Substring(13, 2) && checkdigitstring2000 != rijksregisterNr.Substring(13, 2))
                {
                    errors.Add(Error.Create("Ongeldig rijksregisterNr."));
                }
            }
            else
            {
                if (checkdigit != long.Parse(rijksregisterNr.Substring(13, 2)) && checkdigit2000 != long.Parse(rijksregisterNr.Substring(13, 2)))
                {
                    errors.Add(Error.Create("Ongeldig rijksregisterNr."));
                }

            }

            if (rijksregisterNr.Length != 15)
            {
                errors.Add(Error.Create("rijksregisterNr moet 11 nummers bevatten."));
            }

            if (long.Parse(rijksregisterNr.Substring(3,2)) > 12 || long.Parse(rijksregisterNr.Substring(3, 2)) < 1)
            {
                errors.Add(Error.Create("Ongeldige maand in rijksregisterNr."));
            }

            if(long.Parse(rijksregisterNr.Substring(6, 2)) > 31 || long.Parse(rijksregisterNr.Substring(6, 2)) < 1)
            {
                errors.Add(Error.Create("Ongeldige dag in rijksregisterNr."));
            }


            if (rIZIV.Length != 14)
                {
                    errors.Add(Error.Create("RIZIV moet 11 nummers bevatten."));
                }




            if (afdelingen == null || afdelingen.Length == 0)
            {
                errors.Add(Error.Create("Afdelingen mogen niet leeg zijn."));
            }

            
        string[] afdelingenstring = afdelingen.Cast<string>().ToArray();

        string[] uniekeAfdelingen = afdelingenstring.Distinct().ToArray();


        if (afdelingen.Length != uniekeAfdelingen.Length) { 
                errors.Add(Error.Create("iedere arts kan niet 2 keer dezelfde afdeling hebben"));
        }
     

            if (errors.Any())
                {
                    return Result<Arts>.Failure(errors);
                    //<(string rijksregisterNr, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen)>.Failure(errors); ;
                }

                return Result<Arts>.Success(new Arts(rijksregisterNr, naam, voornaam, rIZIV, specialisatie, afdelingen));
            
        }
       
   


    }
}


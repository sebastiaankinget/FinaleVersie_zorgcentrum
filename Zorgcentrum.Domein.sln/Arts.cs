using NUnit.Framework.Internal;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
using Zorgcentrum.BuildingBlocks.Results;
using Zorgcentrum.domein;
namespace Zorgcentrum.domein
{
    public class Arts : Persoon
    {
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

        public Arts(string rijksregisternummer, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen) : base(rijksregisternummer, naam, voornaam)
        {
            Afdelingen = afdelingen;
            RIZIV = rIZIV;
            Specialisatie = specialisatie;
        }

        public static Arts Create(string rijksregisternummer, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen)
        {
            var errors = new List<Error>();

            if ( rIZIV.Length != 14)
            {
                errors.Add(Error.Create("RIZIV moet 11 nummers bevatten."));
            }


            if (errors.Any())
            {
                return Arts <(string rijksregisternummer, string naam, string voornaam, string rIZIV, string specialisatie, string[] afdelingen)>.Failure(errors); ;
            }

            return new Arts(rijksregisternummer, naam, voornaam, rIZIV, specialisatie, afdelingen);
        }


        public bool IsOngeldigRIZIV( )
        {
            if (RIZIV.Length != 14)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}


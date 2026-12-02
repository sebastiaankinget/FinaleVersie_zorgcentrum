using System;
using System.ComponentModel.DataAnnotations;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Markup;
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
            
            return new Arts(rijksregisternummer, naam, voornaam, rIZIV, specialisatie, afdelingen);
        }





    }
}


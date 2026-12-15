
using System;
using Zorgcentrum.ApplicationServices;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using static System.Runtime.InteropServices.JavaScript.JSType;


internal class Program
{
    static void Main(string[] args)
    {



        string rijksregisternummer = "03.08.19-997.36";


        string rijkregisternummereerste9 = "";
        for (int i = 0; i < 12; i++)
        {
            if (char.IsDigit(rijksregisternummer[i]))
            {
                rijkregisternummereerste9 += rijksregisternummer[i];
            }
        }
       
        


        long rijkregisternummereerste9GedeeldDoor97 = long.Parse(rijkregisternummereerste9) / 97;

        long rijkregisternummereerste9VermenigvuldigdDoor97 = rijkregisternummereerste9GedeeldDoor97 * 97; 

        long module97 = int.Parse(rijkregisternummereerste9) - rijkregisternummereerste9VermenigvuldigdDoor97;

        long checkdigit = 97 - module97;


        string rijkregisternummereerste9Plus2 = "2" + rijkregisternummereerste9;

         rijkregisternummereerste9GedeeldDoor97 = long.Parse(rijkregisternummereerste9Plus2) / 97;

         rijkregisternummereerste9VermenigvuldigdDoor97 = rijkregisternummereerste9GedeeldDoor97 * 97;

        module97 = long.Parse(rijkregisternummereerste9Plus2) - rijkregisternummereerste9VermenigvuldigdDoor97;

        long checkdigit2000 = 97 - module97;



        Console.WriteLine(rijkregisternummereerste9Plus2);
        Console.WriteLine(rijkregisternummereerste9GedeeldDoor97);
        Console.WriteLine(rijkregisternummereerste9VermenigvuldigdDoor97);
        Console.WriteLine(module97);

        Console.WriteLine(checkdigit2000);
      

        string laatste2 = rijksregisternummer.Substring(13, 2);
        
          
        
        


        Console.WriteLine("Welkom wil je runnen");
        int keuze = int.Parse(Console.ReadLine());
        Console.WriteLine(keuze);
        switch (keuze)
        {
            case 1:
                ApplicationPatienten.RunPatiënten();
                break;

            case 2:
                ApplicationArtsen.RunArtsen();
                break;
            case 3:
                ApplicationAfspraken.RunAfspraken();
                break;


        }
    }
}
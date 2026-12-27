
using NUnit.Framework.Constraints;
using System;
using System.Diagnostics;
using Zorgcentrum.ApplicationServices;
using Zorgcentrum.BuildingBlocks.Result;
using Zorgcentrum.domein;
using Zorgcentrum.infrastructuur;
using static System.Runtime.InteropServices.JavaScript.JSType;


internal class Program
{
    static void Main(string[] args)
    {
        

        Console.WriteLine("Welkom wil je runnen");
        int keuze = int.Parse(Console.ReadLine());
        Console.WriteLine(keuze);
        switch (keuze)
        {
            case 1:
            //    ApplicationPatienten.RunPatiënten();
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
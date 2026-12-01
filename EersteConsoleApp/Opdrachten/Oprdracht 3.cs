using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

internal class Opdracht_3
{
    public void Start()
    {
        Console.WriteLine("Wat voor weer is het?\nZonnig || Regen || Bewolkt");
        string weer = Console.ReadLine();
        string tip;

        if (weer == null) 
        { return;
        }

        switch (weer.Trim().ToLowerInvariant())
        {
            case "zonnig":
            tip = "Geniet van de zon en denk aan zonnebrand";
                break;

            case "regen":
            tip = "Neem een paraplu mee";
                break;

            case "bewolkt":
            tip = "Maak een wandeling in de frisse lucht";
                break;

            default:
                Console.WriteLine("kies één van de keuzes a.u.b");
                return;

        }

        Console.Write("Hoeveel graden is het? ");
        if (!double.TryParse(Console.ReadLine(), out double temperatuur))
        {
            Console.WriteLine("Vul een getal in, bijvoorbeeld 10.");
            return;
        }

        if(temperatuur < 15)
        {
            tip += " en trek ook een jas aan.";

        }
        else { tip += " en je hoeft geen jas aantrekken"; }

        Console.WriteLine(tip);
    }

}

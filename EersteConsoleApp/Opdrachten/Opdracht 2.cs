using System;

internal class Opdracht_2
{
    public void Start()
    {

        //onzeo string en bool
        string kamer = "gang";
        bool heeftBackdoorSleutel = false;
        bool heefttuinsleutel = false;
        bool running = false;
        


        //deze gaat verschijnen voor dat enter drukt.
        Console.WriteLine("Welkom bij de Tekst-Game!");
        Console.WriteLine("Zoek de sleutel en probeer via de achtertuin te ontsnappen.\nKijk uit voor de trap!\n");
        Console.WriteLine("Druk op Enter om te beginnen......");


        //Als je enter drukt, deze gaat voor de triggerd worden en gaat running treu worden.
        while (!running)
        {
            if (Console.ReadKey(true).Key == ConsoleKey.Enter)
            {
                running = true;
            }
        }

     
        while (running)
        {
            Console.WriteLine($"\nJe staat in de {kamer}.");

            switch (kamer)
            {
                case "gang":
                    Console.WriteLine($"Woonkamer |Achtertuin | Trap | Slaapkamer | waskamer \n");
                    break;

                case "woonkamer":
                    if (!heefttuinsleutel)
                    {
                        Console.WriteLine("Je vindt de tuinsleutel en neemt hem mee.");
                        heefttuinsleutel = true;
                    }

                    Console.WriteLine($"Gang |Achtertuin | Trap | Slaapkamer\n");
                    break;

                case "achtertuin":
                    if (heefttuinsleutel && heeftBackdoorSleutel)
                    {
                        Console.WriteLine("Je opent het achterdeur en het achtertuinhek met de sleutel. Je wint!");
                        return;
                    }


                    Console.WriteLine("Buiten deur en Het tuinhek zit op slot\nJe hebt 2 sleutels nodig om het ontsnappen.");
                    Console.WriteLine($"Gang | Woonkamer | Trap | Slaapkamer\n");
                    break;

                case "slaapkamer":
                    if (!heeftBackdoorSleutel)
                    {
                        Console.WriteLine("Je hebt de Achterdeur sleutel gevonden!");
                        heeftBackdoorSleutel = true;
                    }
                    Console.WriteLine("Gang |Achtertuin | Trap | Woonkamer");
                    break;

                case "trap":
                    if (heefttuinsleutel || heeftBackdoorSleutel)
                    {
                        Console.WriteLine("Je struikelt op de trap. Je verliest één van de sleutels!");
                        return;
                   
                  }


                    Console.WriteLine($"Gang |Achtertuin | Woonkamer | Slaapkamer\n");
                    break;

                case "voordeur":
                    Console.WriteLine("De voor deur is een tech voordeur,\nsucces met een rocketlauncher vinden");
                    break;
            }

            Console.Write("Welke kamer wil je binnengaan? ");
            string invoer = Console.ReadLine();
            if (invoer == null)
            {
                return;
            }

            string keuze = invoer.Trim().ToLowerInvariant();
            switch (keuze)
            {
                case "gang":
                case "woonkamer":
                case "achtertuin":
                case "trap":
                case "slaapkamer":
                case "voordeur":
                    if (keuze == kamer)
                    {
                        Console.WriteLine("\nJe bent al in die kamer. Kies een uitgang!");
                    }   
                    else
                    {
                        kamer = keuze;
                    }
                    break;

                default:
                    Console.WriteLine("\nTyp een van de getoonde kamernamen!");
                    break;
            }
        }
    }
}

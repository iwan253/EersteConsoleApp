using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

internal class Opdracht_5
    {
   public void Start()
    {
        Console.WriteLine("Getallen 1 t/m 10");
        for (long i = 1; i <= 10;i++)
        {
            Console.WriteLine(i);
        }
        
        Console.WriteLine("\nTafel van 5");
        for (long i = 5; i <= 50; i+=5)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Welke tafel wilt u weten?\nVoer een getal");
        if (int.TryParse(Console.ReadLine(), out int tafel)) {}
        else
        {
            Console.WriteLine("Vul een heel getal in, bijvoorbeeld 10.");
        }
        
        Console.WriteLine("en tot hoeveel wilt u dat het gerekend worden?\nVoer een getal");
        if (int.TryParse(Console.ReadLine(), out int max)) {}
        else {
            Console.WriteLine("Vul een heel getal van minstens 1 in.");
            return;
        }
       

        for (int i=  1; i <= max; i++)
        {

            Console.WriteLine(tafel * i);
        }   
    }
    }


using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

internal class Opdracht_1
{
    public void Start()
    {
        Console.WriteLine("type je naam");
        string naam = Console.ReadLine();

        Console.WriteLine("type je leeftijd");
        string leeftijd = Console.ReadLine();

        Console.WriteLine($"Hoi {naam}, je bent {leeftijd} jaar oud!");
    }

}
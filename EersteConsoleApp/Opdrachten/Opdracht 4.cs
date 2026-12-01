using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

   internal class Opdracht_4
    {
    
    public void Start()
    {



        string answer = $"je leeftijd is";  
        int jeleeftijd;
        Console.WriteLine("Op welke jaar bent u geboren?");
        if (int.TryParse(Console.ReadLine(), out int gbtejaar)) {
            lftijdberekenner();
            if (jeleeftijd < 16)
            {
                Console.WriteLine($"{answer } {jeleeftijd}, je mag vruchtsappen drinken");
            }
            else if (jeleeftijd < 18) {
                Console.WriteLine($"{answer} {jeleeftijd}, je mag maximaal energiedrankjes drinken");
                   }
            else {
                Console.WriteLine($"{answer} {jeleeftijd}, je mag drinken wat je wilt en mag ook stemmen");
            }
        }
        else
        {
            Console.WriteLine("Vul een jaartal in, bijvoorbeeld 2010.");

        }

            void lftijdberekenner()
        {
            int huidigejaar = DateTime.Now.Year;
            jeleeftijd = huidigejaar -= gbtejaar;
        }

    }
}

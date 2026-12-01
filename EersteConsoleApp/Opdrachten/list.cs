using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace EersteConsoleApp.Opdrachten
{
    internal class list
    {
       private List<string> namen = new List<string> { "Anna", "Bram", "Aaron" };
       private List<int> nummers = new List<int> {2,5,7};

        private List<bool> checker = new List<bool> {false, false, true};



        public void start()
        {
            namen.Add("George");
            nummers.Add(10);
            checker.Add(false);

            foreach (string getal in namen)
            {
                Console.WriteLine(namen);
            }

            nummers.ForEach(nummers => Console.WriteLine(nummers));
            nummers.ForEach(checker => Console.WriteLine(checker));







        }


    }
}

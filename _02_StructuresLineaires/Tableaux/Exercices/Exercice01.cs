using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux.Exercices
{
    internal class Exercice01
    {
        static void Main(string[] args)
        {
            EventsArray tabEvents = new EventsArray();
            Event event1 = new Event(1, new DateTime(), "Login");
            tabEvents.Add(event1);
        }

    }
}

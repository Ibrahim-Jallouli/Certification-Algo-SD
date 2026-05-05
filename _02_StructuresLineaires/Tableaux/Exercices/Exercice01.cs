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
            EventTimeComparer TimeComparer = new EventTimeComparer();
            DateTime baseTime = DateTime.Now;
            Event e1 = new Event(1, baseTime, "LOGIN");
            Event e2 = new Event(2, baseTime.AddMinutes(2), "VIEW_PAGE");
            Event e3 = new Event(1, baseTime.AddSeconds(5), "CLICK_BUTTON");
            Event e7 = new Event(3, baseTime.AddDays(7), "LOGIN");
            Event e5 = new Event(2, baseTime.AddSeconds(10), "LOGOUT");
            Event e6 = new Event(1, baseTime.AddSeconds(12), "DOWNLOAD");
            Event e4 = new Event(3, baseTime.AddMinutes(15), "ERROR");
            tabEvents.Add(e1);
            tabEvents.Add(e2);
            tabEvents.Add(e3);
            tabEvents.Add(e4);
            tabEvents.Add(e5);
            tabEvents.Add(e6);
            tabEvents.Add(e7);

            tabEvents.Print();
            tabEvents.Sort();

            Console.WriteLine();
            tabEvents.Print();

            tabEvents.Sort(TimeComparer);

            Console.WriteLine();
            tabEvents.Print();

            Console.WriteLine($"nombre de login {tabEvents.NbrTodayLogins()}");
            tabEvents.GetUser1Logs();


            List<Event> eventList = new List<Event>();
            eventList = tabEvents.ToList();

            Console.WriteLine();
            Console.WriteLine("List : ");
            foreach (var item in eventList)
            {
                Console.WriteLine(item.ToString());
            }


        }

    }
}

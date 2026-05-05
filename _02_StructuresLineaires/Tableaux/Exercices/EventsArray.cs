using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux.Exercices
{
    internal class EventsArray
    {
        private Event?[] events;
        private int count = 0;
        private int capacity = 5;

        public EventsArray()
        {
            events = new Event?[capacity];
        }

        public int TabLength()
        {
            return count;
        }
        
        public void Clear()
        {
            for (int i = 0; i < count; i++)
            {
                events[i] = null;
            }
            count = 0;
        }

        public void Add(Event e)
        {
            if(count == capacity)
            { 
                capacity = capacity * 2;
                var temp = new Event[capacity];
                Array.Copy(events,temp, count);
                events = temp;

            }
            events[count] = e;
            count++;
        }

        public int IndexOfEvent(Event e)
        {
            if(count == 0)
            {
                return -1;
            }
            for(int i = 0; i < count; i++)
            {
                if (Equals(events[i], e))  // interesting move
                {
                    return i;
                }
            }
            return -1;
        }

        public void Remove(Event e) 
        {
            var index = IndexOfEvent(e);
            if (index == -1)
            {
                throw new InvalidOperationException("Event not found");
            }

            for (int i = index; i < count-1; i++)
            {
                events[i] = events[i + 1];
            }
            events[count -1] = null;
            count--;
        }

        public void Sort()
        {
            Array.Sort(events, 0, count);
        }

        public void Sort(IComparer<Event> comparer)
        {
            Array.Sort(events, 0, count, comparer);
        }


        public void Print()
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(events[i]);
            }
        }

        public int NbrTodayLogins()
        {
            var today = DateTime.Today;
            return events.Where(x=> x != null && "LOGIN".Equals(x.Action) && x.Timestamp >= today && x.Timestamp < today.AddDays(1)).Count();
        }

        public void GetUser1Logs()
        {
            Console.WriteLine("USER 1 LOGS : ");
             events.Where(x => x != null && x.UserId == 1).ToList().ForEach(x=> Console.WriteLine(x));
        }
        public List<Event> ToList()
        {
            return events
                .Where(x => x != null)
                .Select(x => x!) // null-forgiving operator
                .ToList();
        }
    }
}
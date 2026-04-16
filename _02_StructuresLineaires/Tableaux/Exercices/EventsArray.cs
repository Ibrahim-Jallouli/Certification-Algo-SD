using System;
using System.Collections.Generic;
using System.Linq;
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
    }
}
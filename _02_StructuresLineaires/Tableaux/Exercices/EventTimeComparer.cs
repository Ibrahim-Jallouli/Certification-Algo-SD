using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux.Exercices
{
    internal class EventTimeComparer : IComparer<Event>
    {
        public int Compare(Event? x, Event? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;

            return DateTime.Compare(x.Timestamp, y.Timestamp);
        }
    }
}

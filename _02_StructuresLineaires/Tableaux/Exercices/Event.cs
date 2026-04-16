using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux.Exercices
{
    internal class Event
    {
        private int userId { get; set; }
        private DateTime timestamp { get; set; }
        private string action { get; set; }

        public Event(int userId, DateTime timestamp, string action)
        {
            this.userId = userId;
            this.timestamp = timestamp;
            this.action = action;
        }

        public override bool Equals(object? obj)
        {
            if(obj == null) return false;

            Event? e = obj as Event;
            if (e == null) return false;

            return this.timestamp == e.timestamp && this.userId == e.userId && this.action==e.action;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(userId, timestamp, action);
        }

    }
}

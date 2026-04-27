using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux.Exercices
{
    internal class Event : IComparable<Event>
    {
        public int UserId { get; }
        public DateTime Timestamp { get;}
        public string Action { get; }

        public Event(int userId, DateTime timestamp, string action)
        {
            this.UserId = userId;
            this.Timestamp = timestamp;
            this.Action = action;
        }

        public override bool Equals(object? obj)
        {
            if(obj == null) return false;

            Event? e = obj as Event;
            if (e == null) return false;

            return this.Timestamp == e.Timestamp && this.UserId == e.UserId && this.Action==e.Action;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(UserId, Timestamp, Action);
        }

        public override string ToString()
        {
            return $"Uid: {this.UserId}, Action: {this.Action}, Time: {this.Timestamp.ToString()}";
        }

        public int CompareTo(Event? other)
        {
            if(other == null) return 1;
            return string.Compare(this.Action, other.Action, StringComparison.OrdinalIgnoreCase);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux
{
    internal class TableauDynamiquesSet
    {
        private HashSet<string> items;
        public TableauDynamiquesSet()
        {
            items = new HashSet<string>();
        }

        public void Print()
        {
            Console.Write("T : ");
            foreach (string item in items)
            {
                Console.Write($"{item} ");
            }
        }

        public void Add(string item)
        {
            items.Add(item);
        }

        public void Remove(string item)
        {
            items.Remove(item);
        }

        public bool Contains(string item)
        {
            return items.Contains(item);
        }

        public void GetHashCodeItem()
        {
            Console.WriteLine("HashSet preview : ");
            foreach (string item in items)
            {
                Console.WriteLine($"{item} : {item.GetHashCode()}");
            }
        }

        public List<string> Sort()
        {
            var temp = items.ToList();
            temp.Sort();
            return temp ;
        }
    }
}

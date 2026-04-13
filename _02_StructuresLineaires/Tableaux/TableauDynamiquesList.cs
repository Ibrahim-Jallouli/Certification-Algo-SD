using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux
{
    internal class TableauDynamiquesList
    {
        private List<int> items;

        public TableauDynamiquesList()
        {
            items = new List<int>();
        }

        public void Print()
        {
            Console.Write("T : ");
            foreach (int item in items)
            {
                Console.Write($"{item} ");
            }
        }
        public void Add(int item)
        {
            items.Add(item);
        }

        public void AddItems(List<int> items)
        {
            foreach (int item in items)
            {
                this.items.Add(item);
            }
        }

        public void Remove(int item)
        {
            items.Remove(item);
        }

        public void RemoveAtIndex(int index)
        {
            items.RemoveAt(index);
        }

        public bool Contains(int item)
        {
            return items.Contains(item);
        }

        public int Contrains(int item)
        {
            return items.IndexOf(item);
        }

        public void Sort()
        {
            items.Sort();
        }


    }
}

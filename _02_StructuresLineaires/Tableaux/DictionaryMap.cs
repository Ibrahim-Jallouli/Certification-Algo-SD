using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux
{
    internal class DictionaryMap
    {
        private Dictionary<int,string> map;
        public DictionaryMap()
        { 
            map = new Dictionary<int,string>();
        }

        public void Print()
        {
            foreach (var key in map.Keys)
            {
                Console.WriteLine($"map : ({key},{map[key]})");
            }
        }

        public void Add(int key,string value)
        {
            map.Add(key,value);
        }
        public void Remove(int key)
        {
            map.Remove(key);
        }
    }
}

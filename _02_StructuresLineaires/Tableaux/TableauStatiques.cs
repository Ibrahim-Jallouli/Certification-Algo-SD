using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Certification_Algo_SD._02_StructuresLineaires.Tableaux
{
    internal class TableauStatiques
    {
        private int count = 0;
        private int[] items;
        
        public TableauStatiques(int size)
        {
            this.items = new int[size];
        }
        public void Print()
        {
            Console.WriteLine(string.Join(",", items));
        }

        public void AddElement(int element)
        {
            if(count < items.Length)
            {
                items[count] = element;
                count++;
            }
            else
            {
                int[] temp = new int[count + 1];
                Array.Copy(items,temp,items.Length);
                temp[count] = element;
                items = temp;
                count++;
            }
        }
        public void AddElements(int[] elements)
        {
            for(int i=0; i < elements.Length; i++)
            {
                if (count < items.Length)
                {
                    items[count] = elements[i];
                    count++;
                }
                else
                {
                    int[] temp = new int[items.Length + elements.Length - i ];
                    Array.Copy(items, temp, items.Length);
                    while(i< elements.Length)
                    {
                        temp[count] = elements[i];
                        i++;
                        count++;
                    }
                    items = temp;
                }
            }
        }

        private void Decalage(int[]items,int index)
        {
            int tempItem1 = items[index];
            items[index] = 0;

            for (int i = index; i < count; i++)
            {
                items[index] = items[i + 1];
                items[i+1] = tempItem1;
                tempItem1 = items[index];
            }
            Console.WriteLine(string.Join(",", items));
        }
        public void AddElementAtIndex(int index, int element)
        {
            if (index < 0 || index >= count+1)
            {
                throw new ArgumentOutOfRangeException("index error");
            }
            if (count < items.Length)
            {
                Decalage(items, index);
                items[index] = element;
            }
            else
            {
                int[] temp = new int[count+1];
                Array.Copy(items,temp,count);
                items = temp;
                Decalage(items, index);
                items[index] = element;
            }
            count++;
        }

        public bool DeleteElementAtIndex(int index)
        {
            if (index < 0 || index >= count)
            {
                return false;
            }
            for (int i = index; i < count - 1; i++)
            {
                items[i] = items[i + 1];
            }
            items[count - 1] = 0;
            count--;

            return true;
        }

        public int IndexOfElement(int element)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i] == element)
                    return i;
            }
            return -1; 
        }


        public int GetElement(int index)
        {
            if(index < 0 || index >= count)
            {
                return -1;
            }
            return items[index];
        }

        public void SetElement(int index, int element)
        {
            if(index <0 || index >= count)
            {
                throw new ArgumentOutOfRangeException("index");
            }
            items[index] = element;
        }

        public void Clear()
        {
            for(int i=0; i<count; i++)
            {
                items[i] = 0;
            }
            count = 0;
        }

        public bool Contains(int element)
        {
            int i = 0;
            while (i < count && items[i] != element)
            {
                i++;
            }
            return i != items.Length;
        }

        public void Sort()
        {
            Array.Sort(items);
        }

        public int StrStr(string haystack, string needle)
        {
            int i = 0;
            while (i < haystack.Length)
            {
                while (i < haystack.Length && haystack[i] != needle[0])
                {
                    i++;
                }

                int result = i;
                int j = 0;
                Console.WriteLine(haystack[i]);
                while (j < needle.Length && i < haystack.Length && haystack[i] == needle[j])
                {
                    i++;
                    j++;
                }

                if (j == needle.Length)
                {
                    return result;
                }
                i = result + 1;
            }

            return -1;
        }
    }
}

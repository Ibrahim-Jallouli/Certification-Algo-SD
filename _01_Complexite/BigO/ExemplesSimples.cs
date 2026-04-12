using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Certification_Algo_SD._01_Complexite.BigO
{
    internal class ExemplesSimples
    {
        private int[] numbers;
        public ExemplesSimples(int size)
        {
            numbers = new int[size];
            for (int i = 0; i < size; i++) 
                numbers[i] = RandomNumberGenerator.GetInt32(10);

        }
        public void PrintElement(int i)
        {
            Console.WriteLine($"T[{i}] : {numbers[i]}");
        }

        public void PrintElements()
        {
            for (int i = 0; i < numbers.Length; i++)
                Console.WriteLine($"T[{i}] : {numbers[i]}");
        }

        public void PrintCombinaison()
        {
            for (int i = 0; i < numbers.Length; i++)
                for (int j = 0; j < numbers.Length; j++)
                    Console.WriteLine($"{numbers[i]},{numbers[j]}");

        }
    }
}

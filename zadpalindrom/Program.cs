using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadpalindrom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();
            char[] arr = word.ToCharArray();
            char[] arr2 = arr.Reverse().ToArray();
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != arr2[i])
                {
                    Console.WriteLine("False");
                    return;
                }
            }
            Console.WriteLine("True");
        }
    }
}

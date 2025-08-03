using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = new string[5];

                Console.WriteLine("Palindrome Detector");

                for (int i = 0; i < 5; i++)
                {
                    Console.Write($"Enter word #{i + 1}: ");
                    words[i] = Console.ReadLine().ToLower();
                }

                Console.WriteLine("\n Results:");

                foreach (string word in words)
                {
                    string reversed = "";
                    for (int i = word.Length - 1; i >= 0; i--)
                    {
                        reversed += word[i];
                    }

                    if (word == reversed)
                    {
                        Console.WriteLine($"{word} → Palindrome");
                    }
                    else
                    {
                        Console.WriteLine($"{word} → Not a Palindrome");
                    }
                }
            
        }

    }
}


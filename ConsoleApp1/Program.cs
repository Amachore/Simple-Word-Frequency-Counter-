using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PlaterNameRemake
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string UserMessage =  "Write a sentence:";
            Console.WriteLine(UserMessage);
            string UserInput = Console.ReadLine();
            string[] words = UserInput.Split(' ');
            Dictionary<string, int> wordCount = new Dictionary<string, int >();
            foreach (string word in words)
            {
                if (wordCount.ContainsKey(word))
                {
                    wordCount[word]++;
                }
                else
                {
                    wordCount[word] = 1;
                }
            }
            Console.WriteLine("Word Frequency Count:");
            foreach (var pair in wordCount)
            {
                Console.WriteLine($"{pair.Key} -> {pair.Value}");
            }
        }
    }
}
using System;
using System.Collections.Generic;

namespace Section_B_Vowel_QuickFire
{
    class Program
    {
        static void Main(string[] args)
        {
            string word = "xerxes";
            //char[] realVowels = { 'a', 'e', 'i', 'o', 'u' };
            List<char> realVowels = new List<char> { 'a', 'e', 'i', 'o', 'u' };
            List<char> wordVowels = new List<char>();
            foreach (var item in word)
            {
                if (realVowels.Contains(item))
                {
                    wordVowels.Add(item);
                }
            }
            string answer = "";
            foreach (var item in word)
            {
                if (realVowels.Contains(item))
                {
                    answer += Convert.ToString(wordVowels[wordVowels.Count-1 ]);
                    wordVowels.RemoveAt(wordVowels.Count-1 );
                }
                else
                {
                    answer += Convert.ToString(item);
                }
            }
            Console.WriteLine(answer);
        }
    }
}


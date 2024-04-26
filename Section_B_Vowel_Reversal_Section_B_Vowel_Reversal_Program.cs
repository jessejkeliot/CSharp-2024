using System.Collections.Generic;

namespace Section_B_Vowel_Reversal;

class Program
{
    static void Main(string[] args)
    {
        List<char> WordVowels = new List<char>();
        List<int> VowelIndexes = new List<int>();

        //put vowels in
        char[] realvowels = { 'a', 'e', 'i', 'o', 'u'};
        string word = "persepolis";
        for (int i = 0; i < word.Length; i++)
        {
            if (realvowels.Contains(word[i]))
            {
                WordVowels.Add(word[i]);
                VowelIndexes.Add(i);
            }
        }
        foreach (var item in WordVowels)
        {
            Console.WriteLine(item);
        }
        //trying
        string final = "";
        int count = 0;
        for (int i = 0; i < word.Length; i++)
        {
            if (realvowels.Contains(word[i]))
            {
                //get the index of i in the array Vowel Indexes
                final += Convert.ToString(WordVowels[WordVowels.Count -1]);
                WordVowels.RemoveAt(WordVowels.Count - 1);
            }
            else
            {
                final += Convert.ToString(word[i]);
            }
        }
        Console.WriteLine(final);
    }
}


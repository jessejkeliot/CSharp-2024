using System;

namespace Pig_Latin_QuickFire
{
    class Program
    {
        static void Main(string[] args)
        {
            string sentence =" ";
            while (sentence!="")
            {
                Console.WriteLine("Enter sentence");
                sentence = Console.ReadLine();
                if (sentence != "")
                {
                    Console.WriteLine(Piglatinise(sentence));
                }
            }

        }

        static string Piglatinise(string sentence)
        {
            string latin = "";
            foreach (var item in sentence.Split(" "))
            {
                //Console.WriteLine(item);
                latin += Piglatinword(item);
                //Console.WriteLine(Piglatinword(item));
                latin += " ";
            }
            return latin;
        }
        static string Piglatinword(string word)
        {
            
            return word.Substring(1, word.Length -1) + word[0] + "ay";
        }
    }
}


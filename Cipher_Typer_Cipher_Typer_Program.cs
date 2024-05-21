using System;

namespace Cipher_Typer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Type as you like and watch it convert");
            while (true)
            {
                char key = Console.ReadKey(intercept: true).KeyChar;

                Console.Write(Text2Cipher(key));
            }
        }
        static char Text2Cipher(char a)
        {
            int shift = 2;
            int d = (Convert.ToInt16(a) + shift);
            char c = (char)d;
            return c;
        }
    }
}


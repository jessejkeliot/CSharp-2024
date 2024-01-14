using System;

namespace june_2018_primes
{
    class Program
    {
        static void Main(string[] args)
        {
            bool replay = true;
            while (replay==true)
            {
                Console.WriteLine("Please enter a number");
                int n = Convert.ToInt32(Console.ReadLine());
                if (n<=1)
                {
                    Console.WriteLine("Not greater than 1");
                }
                else
                {
                    bool x = PrimeCheck(n);
                }
                Console.WriteLine("Try Again? Press Enter, else type");
                string ask = Console.ReadLine();
                if (ask != "")
                {
                    replay = false;
                }
            }

            
        }
        static bool PrimeCheck(int num) {
            if (num==2)
            {
                Console.WriteLine("Is prime");
                return true;
            }
            if (num%2==0)
            {
                Console.WriteLine("Is not prime");
                return false;
            }
            for (int i = num/2 + 1; i > 2; i--)
            {
                if (num%i ==0)
                {
                    Console.WriteLine(i);
                    Console.WriteLine("Is not prime, divisable by", i);
                    return false;

                }
            }
            Console.WriteLine("Is prime");
            return true;
        }

    }
}


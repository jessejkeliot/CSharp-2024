namespace Longest_Collatz_Sequence;

class Program
{
    static void Main(string[] args)
    {
        int longestChainLength = 0;
        int currentChainLength = 0;
        int longestChainLengthNumber = 3;
        for (int i = 999999; i >1; i--)
        {
            Console.WriteLine(i);
            currentChainLength = Collatz(i);
            if (currentChainLength > longestChainLength)
            {
                longestChainLength = currentChainLength;
                longestChainLengthNumber = i;
            }
        }
        Console.WriteLine("Count" + longestChainLength);
        Console.WriteLine(longestChainLengthNumber);
    }
    static int Collatz(long f)
    {
        long m = f;
        int count = 0;
        while (m != 1)
        {
            if (isEven(m))
            {
                m = m / 2;
            }
            else
            {
                m = 3 * m + 1;
            }
            count++;
            //Console.WriteLine(m);
        }
        return count;
    }
    static bool isEven(long f)
    {
        return f % 2 == 0;
    }
}


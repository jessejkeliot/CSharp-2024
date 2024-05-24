namespace Number_Spiral_Diagonals;

class Program
{
    static void Main(string[] args)
    {
        int x = 1001;
        int count = 0;
        for (int n = 0; n < x/2 +1; n++)
        {
            for (int i = 0; i <= 3; i++)
            {
                int m = (2 * n + 1) * (2 * n + 1) - i*2*n;
                Console.WriteLine(m);
                count += m;
            }

        }
        count -= 3;
        Console.WriteLine(count);
    }
}


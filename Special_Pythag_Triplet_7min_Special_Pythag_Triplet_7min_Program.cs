namespace Special_Pythag_Triplet_7min;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(pythagtripx()); 
    }
    static int pythagtripx()
    {
        //ia, jb, hc
        for (int i = 1; i < 1000; i++)
        {
            for (int j = 1; j < i; j++)
            {
                for (int k = 1; k < j; k++)
                {
                    if (k*k + j*j == i*i)
                    {
                        Console.WriteLine();
                        Console.WriteLine(k);
                        Console.WriteLine(j);
                        Console.WriteLine(i);
                        if (i + j + k == 1000)
                        {
                            return i * k * j;
                        }
                    }
                }
            }
        }
        return 5;
    }
}


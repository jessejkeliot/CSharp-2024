namespace Try2_Multimodal;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many digits");
        int length = Int16.Parse(Console.ReadLine());
        int[] ints = new int[length];
        Console.WriteLine("Enter them please");
        for (int i = 0; i < length; i++)
        {
            ints[i] = int.Parse(Console.ReadLine());
        }
        int max = 0;
        int oldmax = 0;
        int current = 0;
        for (int i = 0; i < length; i++)
        {
            current = 1;
            for (int x = i+1; x < length; x++)
            {
                if (ints[x] == ints[i])
                {
                    current++;
                }
            }
            if (current >= max)
            {
                oldmax = max;
                max = current;
            }
        }
        if (oldmax == max)
        {
            Console.WriteLine("Data was Multimodal");
        }
        else
        {
            Console.WriteLine(max);
        }
    }
}

//8 minuter nice



namespace Section_B_2020_Timed;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("How many digits");
        int n = Int16.Parse(Console.ReadLine());
        List<int> ints = new List<int>();
        for (int i = 0; i < n; i++)
        {
            ints.Add(Int16.Parse(Console.ReadLine()));
        }
        int most = 0;
        int oldmost = 0;
        int current = 0;
        List<int> uniqueints = new List<int>();
        foreach (var item in ints)
        {
            if (!uniqueints.Contains(item))
            {
                uniqueints.Add(item);
            }
        }

        for (int i = 0; i < uniqueints.Count; i++)
        {
            current = 0;
            for (int x= i; x < n; x++)
            {
                if (ints[x] == uniqueints[i])
                {
                    current++;
                }
            }
            if (current >= most)
            {
                oldmost = most;
                most = current;
            }
            Console.WriteLine();
            Console.WriteLine(ints[i]);
            Console.WriteLine(current);
            Console.WriteLine(most);
            Console.WriteLine("oldmost = " + oldmost);
        }
        if (oldmost == most)
        {
            Console.WriteLine();
            Console.WriteLine("Data was multimodal");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(most);
        }

    }
}

//23 mins. Not great but just missed out on the equals sign i think. Gonna give 5 mins for next try;
namespace Section_b_2020_Harshad_Try1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("enter n");
        int n = int.Parse(Console.ReadLine());
        findHarshad(n);
    }

    static int findHarshad(int n)
    {
        int count = 0;
        int x = 0;
        while (count!= n)

        {
            x++;
            string intstring = x.ToString();
            int xcount = 0;
            for (int i = 0; i < x.ToString().Length; i++)
            {
                xcount += int.Parse(intstring[i].ToString());
            }
            if (x%xcount == 0)
            {
                count++;
            }

        }
        Console.WriteLine(x);
        return x;
    }
}

//11 mins
//what we need to remember is that to convert from a char to an int using parse you must first convert the char to a string before parsing it.

//As seen below.

// xcount += int.Parse(intstring[i].ToString());


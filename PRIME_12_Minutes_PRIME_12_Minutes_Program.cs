namespace PRIME_12_Minutes;

class Program
{
    static void Main(string[] args)
    {
        string f = "y";
        while (f[0] == 'y')
        {
            Console.WriteLine("Enter Number");
            string a = Console.ReadLine();
            bool valid = IsPrime(Int32.Parse(a));
            Console.WriteLine(valid);
            Console.WriteLine("Again?");
            f = Console.ReadLine();
        }

    }
    static bool IsPrime(int n)
    {
        if (n == 2)
        {
            return true;
        }
        if (n==1)
        {
            return false;
        }
        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n%i== 0)
            {
                return false;
            }
        }
        return true;
    }
}


namespace Amicable_Numbers;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Number:  ");
        try
        {
            int n1 = Convert.ToInt32(Console.ReadLine());
            int n2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(isAmicable(n1, n2));
        }
        catch
        {
        }
    }
    static public bool isAmicable(int number1, int number2) {
        List<int> number1factors = factors(number1);
        List<int> number2factors = factors(number2);
        foreach (var item in number1factors)
        {
            Console.WriteLine(item);
        }
        Console.WriteLine(sumof(number1factors));
        if (sumof(number1factors) == number2 && sumof(number2factors) == number1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    static public List<int> factors(int n)
    {
        List<int> f = new List<int>();
        for (int i = 1; i < n/2 +1; i++)
        {
            if (n%i == 0)
            {
                f.Add(i);
            }
        }
        return f;
    }
    static public int sumof(List<int> numbers)
    {
        int count = 0;
        foreach (var item in numbers)
        {
            count += item;
        }
        return count;
    }

}



namespace Goldbachs_Other_Conjecture;

class Program
{
    static void Main(string[] args)
    {
        //Console.WriteLine(iterateOver());
        int[] ddd = new int[] { 3, 2, 1 };
        //Console.WriteLine(ddd[2]);
        //Console.WriteLine(nearestSquare(15));
        int test = 21;
        int[] answer = Goldbach(test);
        Console.WriteLine($"Prime: {answer[0]}, Square: {answer[1]}");
        //Console.WriteLine(iterateOver());
    }
    static int iterateOver()
    {
        int[] d = {1, 1};
        int num = 2;
        while (d[0] != 0 && d[1] != 0)
        {
            num++;
            if (!isEven(num) && !isPrime(num))
            {
                d = Goldbach(num);
                Console.WriteLine(num);
                Console.WriteLine($"Prime: {d[0]}, Square: {d[1]}");
            }
            ;
        }
        return num;
    }
    static int[] Goldbach(int i)
    {
        Console.WriteLine("staring");
       
        //start with smallest prime.
        int currentPrime = 2;
        int offset = 0;
        
        return new int[] { 0, 0 };

        //do
        //{
        //    np = nearestPrime(np);
        //    //use twice squares to try to make i
        //    offset = (i - np) / 2;//offset starts as largest possible value
        //    if (true)
        //    {

            //    }
            //    while (np + offset * offset * 2 != i && np + offset * offset * 2 < i)
            //    {
            //        offset--;
            //    }
            //    if (np + offset * offset * 2 == i)
            //    {
            //        return new int[] {np, offset};
            //    }
            //    //if no solutions work
            //    //go to the second nearest square(below)
            //}
            //while (np + offset * offset * 2 < i && np!= 2);
            //return new int[] {0, 0};
    }
    static int nearestPrime(int n)
    {
        for (int i = n - 1; i > 0; i--)
        {
            if (isPrime(i))
            {
                return i;
            }
        }
        return 0 ;
    }
    static bool isSquare(int n)
    {
        return Math.Sqrt(n) == Convert.ToInt64(Math.Sqrt(n));
    }
    static int nearestSquare(int n) //finds the nearest square below (n)
    {
        int squareRooted = 0;
        do
        {
            squareRooted++;
        }
        while (squareRooted * squareRooted < n);
        squareRooted--;
        return squareRooted * squareRooted;
    }

    static bool isPrime(int n) //composite is just not a prime number
    {
        if (n==2)
        {
            return true;
        }
        if (n<=1)
        {
            return false;
        }
        bool prime = true;
        for (int i = 2; i < Math.Sqrt(n); i++)
        {
            if (n%i==0)
            {
                prime = false;
            }
        }
        return prime;
    }
    static bool isEven(long f)
    {
        return f % 2 == 0;
    }
}


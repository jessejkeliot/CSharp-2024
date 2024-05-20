namespace Number_to_word;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Number between");
        string f = Console.ReadLine();
        int a = Int32.Parse(f);
        Console.WriteLine(ConvertToWord(a));
    }
    static string ConvertToWord(int a)
    {
        string[] layer1 = { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        string[] layer2 = { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };

        return "";
    }
}


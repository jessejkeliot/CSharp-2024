namespace Checking_Dict_functionality;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        string chosen = "biffy";
        Dictionary<char, int> charCounts = new Dictionary<char, int>();
        foreach (char chosenChar in chosen)
        {
            if (charCounts.ContainsKey(chosenChar))
            {
                charCounts[chosenChar] += 1;
            }
            else { charCounts.Add(chosenChar, 1); }
        }
        string chosenPerm = "ffiby";
        Dictionary<char, int> charCountsCopy = new Dictionary<char, int>();
        foreach (char chosenChar in chosenPerm)
        {
            if (charCounts.ContainsKey(chosenChar))
            {
                charCounts[chosenChar] += 1;
            }
            else { charCounts.Add(chosenChar, 1); }
        }
        charCounts.
        Console.WriteLine(charCounts == charCountsCopy);
    }
}


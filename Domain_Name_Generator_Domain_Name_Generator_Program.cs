namespace Domain_Name_Generator;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        List<string> words = convertToList("words.txt");
        foreach (string d in findGoodNames(words, 1000, 5, 7, 2))
        {
            Console.WriteLine(d);
        }
    }
    static List<string> convertToList(string path)
    {
        StreamReader reader = new StreamReader("words.txt");
        List<string> words = new List<string>();
        string line = reader.ReadLine();
        while (line != null)
        {
            words.Add(line);
            line = reader.ReadLine();
        }
        return words;
    }
    static List<string> findGoodNames(List<string> words, int n, int minlength, int maxlength, int wordcount)
    {
        Random rnd = new Random();
        List<string> domains = new List<string>();
        int count = 0;
        while (count < n)
        {
            string currentDomain = "";
            for (int i = 0; i < wordcount; i++)
            {
                currentDomain += words[Convert.ToInt32(rnd.NextInt64(words.Count))];
            }
            if (currentDomain.Length <= maxlength && currentDomain.Length >= minlength)
            {
                domains.Add(currentDomain);
                count++;
            }
        }
        return domains;
    }
}


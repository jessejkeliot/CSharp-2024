namespace SecondWord_From_First_12Min;
//nine minuter.
//use Int32.Parse("55")
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter two words.");
        Console.WriteLine();
        string w1 = Console.ReadLine();
        string w2 = Console.ReadLine();
        bool valid = Works(w1, w2);
        Console.WriteLine(valid);
    }

    static bool Works(string word1, string word2)
    {
        List<char> list1 = word1.ToCharArray().ToList();
        List<char> list2 = word2.ToCharArray().ToList();
        foreach (var item in word2)
        {
            if (list1.Contains(item))
            {
                list1.Remove(item);
                list2.Remove(item);
            }
        }
        if (list2.Count == 0)
        {
            return true;
        }
        return false;
    }
}


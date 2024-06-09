namespace Section_B_2022;
//vowels
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Word");
        string w = Console.ReadLine();
        Console.WriteLine(reverseV(w));
    }
    static string reverseV(string w)
    {
        char[] vowels = { 'a', 'e', 'i', 'o', 'u' };
        List<char> vowelsinword = new List<char>();
        for (int i = 0; i < w.Length; i++)
        {
            if (vowels.Contains(w[i]))
            {
                vowelsinword.Add(w[i]);
            }
        }
        char[] compword = w.ToCharArray();
        for (int i = w.Length -1 ; i >= 0; i--)
        {
            if (vowels.Contains(compword[i]))
            {
                compword[i] = vowelsinword[0];
                vowelsinword.RemoveAt(0);
            }
        }
        string gr = "";
        foreach (var item in compword)
        {
            gr += item.ToString();
        }
        return gr;
    }
}
//11 mins not bad. Although had done this one before and remembered the solution. Pretty clean way of doing it though.


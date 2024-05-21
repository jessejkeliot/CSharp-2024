namespace Making_A_Hasha33xx;

class Program
{
    static void Main(string[] args)
    {
        string a = "benevolent nuclear octopus";
        Console.WriteLine(hashit(a));
    }
    static int hashit(string s)
    {
        char[] chararray = s.ToCharArray();
        int limit = 17;
        int[] intarray = new int[chararray.Length];
        for (int i = 0; i < chararray.Length; i++)
        {
            intarray[i] = Convert.ToInt32(chararray[i]);
        }
        int count = intarray.Sum();
        Console.WriteLine(count);
        count = count * count;
        string countmiddle = Convert.ToString(count);
        countmiddle = countmiddle.Substring(countmiddle.Length / 2 , 2);
        Console.WriteLine(countmiddle);
        int countmiddleint = Int32.Parse(countmiddle);

        return countmiddleint % limit;
    }
}


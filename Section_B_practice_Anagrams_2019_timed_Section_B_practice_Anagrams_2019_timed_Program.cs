namespace Section_B_practice_Anagrams_2019_timed;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Is...");
            string word1 = Console.ReadLine();
            Console.WriteLine("an anagram of... ");
            string word2 = Console.ReadLine();
            Console.WriteLine(isAnagram(word1, word2));
        }
    }

    static bool isAnagram(string word1, string word2)
    {
        List<char> word2list = new List<char>(word2.ToCharArray());
        List<char> word1list = new List<char>(word1.ToCharArray());

            foreach (var letter in word1list)
            {
                if (word2list.Contains(letter))
                {
                    word2list.Remove(letter);
                }
                else
                {
                    return false;
                }
            }
        if (word2list.Count >=0)
        {
            return true;
        }
        return true;

    }
}

//8 MINS
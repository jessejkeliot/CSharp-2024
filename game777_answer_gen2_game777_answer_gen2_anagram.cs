using System;
namespace game777_answer_gen2.utils
{
    public class Anagram
    {
        public static bool isAnagram(string word1, string word2)
        {
            List<char> word2list = new List<char>(word2.ToCharArray()); //is this word an anagram of
            List<char> word1list = new List<char>(word1.ToCharArray()); //this word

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
            if (word2list.Count >= 0)
            {
                return true;
            }
            return true;

        }
    }
}


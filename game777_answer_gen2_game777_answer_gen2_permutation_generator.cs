using System;
namespace game777_answer_gen2.utils
{
    public class PermutationGenerator
    {
        public static List<string> GeneratePermutations(List<char> characters, int maxLength)
        {
            List<string> permutations = new List<string>();
            for (int i = 1; i <= maxLength; i++)
            {
                List<string> currentItem = GeneratePermutationsFixedLength(characters, i);
                for (int f = 0; f < currentItem.Count; f++)
                {
                    permutations.Add(currentItem[f]);
                }
            }
            return permutations;
        }

        private static List<string> GeneratePermutationsFixedLength(List<char> chars, int length)
        {
            List<string> result = new List<string>();
            GeneratePermutationsRecursive(chars, "", length, result);
            return result;
        }

        private static void GeneratePermutationsRecursive(List<char> chars, string current, int maxLength, List<string> result)
        {
            // If the current string has reached the desired length, add it to the result
            if (current.Length == maxLength)
            {
                result.Add(current);
                return;
            }

            // Recursively build permutations by adding each character to the current string
            foreach (char c in chars)
            {
                GeneratePermutationsRecursive(chars, current + c, maxLength, result);
            }
        }
    }
}


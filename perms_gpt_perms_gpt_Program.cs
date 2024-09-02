namespace perms_gpt;
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<char> characters = new List<char> { 'a', 'b', 'c', 'd' }; // Example list of characters
        int length = 7; // Desired length of permutations
        List<string> permutations = GeneratePermutations(characters, 7);
        
        foreach (var perm in permutations)
        {
            Console.WriteLine(perm);
        }
    }
    static List<string> GeneratePermutations(List<char> characters, int maxLength)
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

    static List<string> GeneratePermutationsFixedLength(List<char> chars, int length)
    {
        List<string> result = new List<string>();
        GeneratePermutationsRecursive(chars, "", length, result);
        return result;
    }

    static void GeneratePermutationsRecursive(List<char> chars, string current, int maxLength, List<string> result)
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


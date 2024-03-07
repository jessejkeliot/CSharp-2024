using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;

namespace Word_Scorer
{
    class Program
    {
        static void Main(string[] args)
        {
         
            Dictionary<string, int> WordScoreDict = new Dictionary<string, int>();
            String line;
                string path = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/scrapedfromwordle.txt";
                //comment out below if needed
                path = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/5letterwords2023.txt";
                StreamReader sr = new StreamReader(path);
                line = sr.ReadLine();
                while (line != null)
                {
                    WordScoreDict.Add(line, GetScore(line));
                    line = sr.ReadLine();
                }
            
            
            Console.WriteLine(WordScoreDict.Count);
            WordScoreDict = MergeSortDictionary(WordScoreDict);
            Console.WriteLine(WordScoreDict.Count);
            foreach (var kvp in WordScoreDict)
            {
                Console.WriteLine(kvp.Key);
            }
            
        }

        public static int GetScore(string word)
        {
            Dictionary<char, int> LetterFrequencyDict = new Dictionary<char, int>()
            {
                {'q',14},
                {'z',16},
                {'j',26},
                {'x',34},
                {'v',85},
                {'w',97},
                {'f',109},
                {'k',127},
                {'g',145},
                {'y',159},
                {'b',163},
                {'p',172},
                {'m',186},
                {'u',193},
                {'h',215},
                {'c',253},
                {'d',273},
                {'n',366},
                {'i',406},
                {'l',414},
                {'t',416},
                {'o',458},
                {'r',495},
                {'a',622},
                {'s',638},
                {'e',758}
            };
            Dictionary<char, int> letters = new Dictionary<char, int>();
            //so letter can only be added once
            foreach (char l in word)
            {
                letters.TryAdd(l, 0);
            }
            int count = 0;
            foreach (var item in letters)
            {
                count += LetterFrequencyDict[item.Key];
            }
            return count;
        }

        static Dictionary<string, int> MergeSortDictionary(Dictionary<string, int> dictionary)
        //Recursive dictionary merge sort
        {
            if (dictionary.Count <= 1)
                return dictionary;

            int mid = dictionary.Count / 2;
            var leftDictionary = new Dictionary<string, int>();
            var rightDictionary = new Dictionary<string, int>();

            int i = 0;
            foreach (var kvp in dictionary)
            {
                if (i < mid)
                    leftDictionary.Add(kvp.Key, kvp.Value);
                else
                    rightDictionary.Add(kvp.Key, kvp.Value);

                i++;
            }
            //Recursive part
            leftDictionary = MergeSortDictionary(leftDictionary);
            rightDictionary = MergeSortDictionary(rightDictionary);

            return Merge(leftDictionary, rightDictionary);
        }

        static Dictionary<string, int> Merge(Dictionary<string, int> left, Dictionary<string, int> right)
        {
            var result = new Dictionary<string, int>();
            var leftKeys = new List<string>(left.Keys);
            var rightKeys = new List<string>(right.Keys);
            int leftIndex = 0;
            int rightIndex = 0;

            while (leftIndex < left.Count && rightIndex < right.Count)
            {
                if (left[leftKeys[leftIndex]] >= right[rightKeys[rightIndex]])
                {
                    result.Add(leftKeys[leftIndex], left[leftKeys[leftIndex]]);
                    leftIndex++;
                }
                else
                {
                    result.Add(rightKeys[rightIndex], right[rightKeys[rightIndex]]);
                    rightIndex++;
                }
            }
            while (leftIndex < left.Count)
            {
                result.Add(leftKeys[leftIndex], left[leftKeys[leftIndex]]);
                leftIndex++;
            }

            while (rightIndex < right.Count)
            {
                result.Add(rightKeys[rightIndex], right[rightKeys[rightIndex]]);
                rightIndex++;
            }

            return result;
        }
    }
}


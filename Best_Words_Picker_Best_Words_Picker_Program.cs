using System;
using System.IO;
using System.Collections.Generic;

namespace Best_Words_Picker
{
    class Program
    {
        //finds most frequently used letters using our 5 letter word list.
        static void Main(string[] args)
        {
            String line;
            Dictionary<char, int> letterFreq = new Dictionary<char, int>(); //letter, frequency in list
            char[] letters = "abcdefghijklmnopqrstuvwxyz".ToCharArray(); //26 letters in the alphabet
            try
            {
                StreamReader sr = new StreamReader("/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/scrapedfromwordle.txt");
                line = sr.ReadLine();
                while (line != null)
                {
                    foreach (var letter in line)
                    {
                        if (!letterFreq.ContainsKey(letter))
                        {
                            letterFreq.Add(letter, 1); //add to dictionary if never before seen letter
                        }
                        else
                        {
                            letterFreq[letter] += 1;//count one more
                        }
                    }
                    line = sr.ReadLine();//next line
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
            }
            LF[] pairArray = new LF[26];
            for (int i = 0; i < 26; i++)
            {
                pairArray[i] = new LF(letters[i], letterFreq[letters[i]]);
            }
            //Sorting
            List<LF> pairList = new List<LF>(pairArray);
            MergeSort(pairList, 0, pairArray.Length - 1);
            foreach (var item in pairArray)
            {
                item.Display();
            }
        }
        static void MergeSort(List<LF> dataList, int leftIndex, int rightIndex)
        {
            if (leftIndex < rightIndex)
            {
                int middleIndex = (leftIndex + rightIndex) / 2;
                MergeSort(dataList, leftIndex, middleIndex);
                MergeSort(dataList, middleIndex + 1, rightIndex);
                Merge(dataList, leftIndex, middleIndex, rightIndex);
            }
        }

        static void Merge(List<LF> dataList, int leftIndex, int middleIndex, int rightIndex)
        {
            int leftSize = middleIndex - leftIndex + 1;
            int rightSize = rightIndex - middleIndex;

            List<LF> leftList = new List<LF>(leftSize);
            List<LF> rightList = new List<LF>(rightSize);

            for (int i = 0; i < leftSize; ++i)
                leftList.Add(dataList[leftIndex + i]);
            for (int j = 0; j < rightSize; ++j)
                rightList.Add(dataList[middleIndex + 1 + j]);

            int mergeIndex = leftIndex;
            int leftIndex2 = 0, rightIndex2 = 0;

            while (leftIndex2 < leftSize && rightIndex2 < rightSize)
            {
                if (leftList[leftIndex2].frequency <= rightList[rightIndex2].frequency)
                {
                    dataList[mergeIndex] = leftList[leftIndex2];
                    leftIndex2++;
                }
                else
                {
                    dataList[mergeIndex] = rightList[rightIndex2];
                    rightIndex2++;
                }
                mergeIndex++;
            }

            while (leftIndex2 < leftSize)
            {
                dataList[mergeIndex] = leftList[leftIndex2];
                leftIndex2++;
                mergeIndex++;
            }

            while (rightIndex2 < rightSize)
            {
                dataList[mergeIndex] = rightList[rightIndex2];
                rightIndex2++;
                mergeIndex++;
            }
        }
        class LF
        {
            public char letter;
            public int frequency;

            public LF(char l, int f)
            {
                letter = l;
                frequency = f;
            }
            public void Display()
            {
                Console.WriteLine($"{letter}, {frequency}");
            }
        }
        class WF
        {
            public string word;
            public int frequency;

            public WF(string w, int f)
            {
                word = w;
                frequency = f;
            }
            public void Display()
            {
                Console.WriteLine($"{word}, {frequency}");
            }
        }
    }
}


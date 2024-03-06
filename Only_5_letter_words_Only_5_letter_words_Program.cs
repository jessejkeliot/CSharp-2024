using System;
using System.IO;

namespace Only_5_letter_words
{
    class Program
    {
        //make words.txt, just 5 letter words, a filter
        static void Main(string[] args)
        {
            String line;
            string writingPath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/5letterwordsAlevel.txt";
            string readingPath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/words.txt";
            try
            {
                StreamReader sr = new StreamReader(readingPath);//open words.txt
                StreamWriter sw = new StreamWriter(writingPath, false);//for clearing
                sw.Write(string.Empty);//emptied
                sw.Close();
                StreamWriter tw = new StreamWriter(writingPath);//for appending
                line = sr.ReadLine();
                while (line!=null)
                {
                    if (line.Length == 5)
                    {
                        Console.WriteLine(line);
                        tw.WriteLine(line);
                    }
                        line = sr.ReadLine();
                }
                sr.Close();
                tw.Close();
            }
            finally
            {
            }
        }
    }
}


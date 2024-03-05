using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Wordle_Solver_v1
{
    class WordleResult
    {
        public int Green { get; set; }
        public int Yellow { get; set; }
        public int Grey { get; set; }
    }
    class Program
    {
        //Plan

        //lists needed: greylist, MAXNOs(array), 

        //

        //word object?
        //inputted word object?
        //recursive loop using a function
        //functions for each rule
        //word.satisfies(rule)  == true
        //RangeNO object which is a pair of letter and the max no. of those letters allowed

        //default precedence: Rule 1, Rule 2, Rule 

        //(POSSIBLY TRY TO set precedence of rules according to how many green/yellow/black letters there are
        //rule 1 if letter is green allow only words with same letters in same space or same letter in other places
        //set rangeNOs max value to count of remaining grey/ yellow spaces that are disimilar

        // rule 2 if letter is grey then allow only words that do not include those letters
        //could be done by setting corresponding MAXNOs value to 0;

        // rule 3 if a letter is yellow then only allow words that have that letter in a different place(other than where yellow or green)
        //set MAXNOs value to remaining grey/different yellow spaces

        // rule 4 if a letter is yellow allow words with multiple of that letter in a different place
        // rule 5 if letter 'A' is green in slot 1 and black in slot 5, only allow words that have 1 letter 'A'
        // rule 6 is that, abiding by every other rule, words must be allowed that have

        //rule7 if a letter 'A' is green in one slot and yellow in another
        // any of the green letters also in the remaining spaces
        static void Main(string[] args)
        {
            //string textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/5letterwordsAlevel.txt";
            string textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/5letterwords2023.txt";
            //test below comment out if unuseful if different text file used
            //textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/scrapedfromwordle.txt";
            textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/SORTEDBYLF_concise.txt";
            List<string> PossibleWords = ConvertTxt(textFilePath);
            //^removed for debugging
            //List<string> PossibleWords = new List<string>();
            //PossibleWords.Add("links"); PossibleWords.Add("splat"); PossibleWords.Add("gandi"); PossibleWords.Add("trait"); PossibleWords.Add("think"); PossibleWords.Add("shoot"); PossibleWords.Add("under"); PossibleWords.Add("adult"); PossibleWords.Add("email"); PossibleWords.Add("dealt"); PossibleWords.Add("lordy");
            PossibleWords.Add("tocca"); PossibleWords.Add("zesty"); PossibleWords.Add("popal"); PossibleWords.Add("aback"); PossibleWords.Add("abase");
            //testing
            textFilePath = "/Users/jesseeliot/Desktop/Wordle Solver A Level/Textfiles/wordle-answers-alphabetical.txt";
            List<string> answers = ConvertTxt(textFilePath);
            int avCount = 0;
            string start = "audio";
      
            List<string> unadded = new List<string>();
            for (int i = answers.Count-1; i >= 0; i--) //answers.Count-1
            {
                //Console.WriteLine(i);
                //Console.WriteLine(answers[i]);
                int g = WordleGame(start, PossibleWords, answers[i]);
                if (g>15)
                {
                    unadded.Add(answers[i]);
                }
                else
                {
                    avCount += g;
                    //Console.WriteLine(g);
                }
                //wedge does not work because of my logic of the solver
            }
            Console.WriteLine("Printing failures");
            foreach (var item in unadded)
            {
                Console.WriteLine(item);
            }
            double average = Convert.ToDouble(avCount) / Convert.ToDouble(answers.Count);
            Console.WriteLine($"Average score for starting word {start} is {average}");
            string inputWord;
            char[] lettercolours = new char[5];
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            LetterInfo[] LetterInfoArray = new LetterInfo[26];
            GivenLetterInfo[] inputColoursArray = new GivenLetterInfo[5];
            for (int i = 0; i < 26; i++)
            {
                LetterInfoArray[i] = new LetterInfo(alphabet[i], 0, 3, new List<int>(), new List<int>()); //letter, min, max, colour, (cant be?), (must be)
                //Filter only needs to take into account data it is given that time because the words it is searching through
                //will satisfy all of the previous rules. I was going to have cant be and must be as arrays. No they must be arrays because
                //some words may have two yellows, both in wrong place
            } //set defualt info
            while (PossibleWords.Count > 1)
            {
                AskForWord();
                inputWord = GetMainMenuChoice();
                lettercolours = GetWordleOutput(); //gets the colours of each letter from the user. as an array of chars
                for (int i = 0; i < 5; i++) {inputColoursArray[i] = new GivenLetterInfo(inputWord[i], lettercolours[i]);} //make smaller
                //set LetterInfo values accordingly.
                LetterInfoArray = UpdateLetterInfo(LetterInfoArray, inputColoursArray);
                foreach (var item in LetterInfoArray)
                {
                    item.Display();
                }
                PossibleWords = EfficientFilterWordList(PossibleWords, LetterInfoArray);
                Console.WriteLine(PossibleWords[0]);
            }
        }

        //wordle game

        public static int WordleGame(string startWord, List<string> possibleWordList, string answer)
        {
            string alphabet = "abcdefghijklmnopqrstuvwxyz";
            LetterInfo[] LetterInfoArray = new LetterInfo[26];
            for (int i = 0; i < 26; i++)
            {
                LetterInfoArray[i] = new LetterInfo(alphabet[i], 0, 3, new List<int>(), new List<int>()); //letter, min, max, colour, (cant be?), (must be)
            }
            //possibleWordList.Add("abase");
            string userInput;
            string returnedColours;
            GivenLetterInfo[] inputColoursArray = new GivenLetterInfo[5];
            //Console.WriteLine(startWord);
            userInput = startWord;
            int round = 1;
            do
            {
                round++;
                returnedColours = GetWordleResult(userInput, answer);
                //Console.WriteLine(userInput);
                //Console.WriteLine(returnedColours);
                for (int i = 0; i < 5; i++)
                {
                    inputColoursArray[i] = new GivenLetterInfo(userInput[i], returnedColours[i]);
                }
                LetterInfoArray = UpdateLetterInfo(LetterInfoArray, inputColoursArray);
                possibleWordList = EfficientFilterWordList(possibleWordList, LetterInfoArray);
                if (possibleWordList.Count ==0)
                {
                    round = 100;
                    Console.WriteLine("aldfadfkualskdjfkasjdf;ausdflasdlfuahdlfiugalsdfkjbasldfaldifuagldf");
                    userInput = answer;
                }
                else
                {
                    userInput = possibleWordList[0];
                }

            } while (userInput != answer);
            //Console.WriteLine(round);
            return round;
        }
       
        static string GetWordleResult(string uInput, string answer)
        {
            //must be greens
            string[] colours = new string[5];
            List<char> answerList = answer.ToCharArray().ToList();
            List<char> yellowList = new List<char>();
            List<int> yellowIndexList = new List<int>();
            List<char> greenList = new List<char>();
            List<int> greenIndexList = new List<int>();
            //polka
            //loyal
            for (int i = 0; i < 5; i++)
            {
                if (uInput[i] == answer[i]) //when green
                {
                    colours[i] = "1";
                    greenList.Add(uInput[i]);
                    greenIndexList.Add(i);
                    answerList.Remove(uInput[i]);
                }

            }
            for (int x = 0; x < 5; x++)
            {
                if (answerList.Contains(uInput[x]) && uInput[x] != answer[x]) //when yellow
                {
                    colours[x] = "2";
                    yellowList.Add(uInput[x]);
                    yellowIndexList.Add(x);
                    answerList.Remove(uInput[x]);
                }
                else
                {
                    colours[x] = "3";
                }

            }
            for (int i = 0; i < 5; i++)
            {
                if (uInput[i] == answer[i]) //when green
                {
                    colours[i] = "1";
                }

            }
            //for (int x = 0; x < 5; x++)
            //{
            //    if ((answerList.Contains(uInput[x]) && uInput[x] != answer[x]) || uInput[x] == answer[x])
            //    {

            //    } //when yellow
            //    else
            //    {
            //        colours[x] = "3";
            //    }
            //}


            string colourString = "";
            foreach (var item in colours)
            {

                colourString += item.ToString();

            }
            return colourString;

        }

        //turn filter wordlist into a multi stage filter to be more efficient;
        public static List<string> FilterStage1(List<string> wordList, LetterInfo[] LetterInfoArray)
        {
            //Console.WriteLine();
            //Console.WriteLine("starting stage 1");
            List<string> NewWordList = new List<string>();
            int count1 = 0;
            int count2 = 0;
            int ruleCount;
            foreach (var word in wordList)
            {
                ruleCount = 0;
                LetterInfo[] wordObj = ConvertWord(word, LetterInfoArray);
                foreach (var letterInfo in LetterInfoArray)
                {
                    int letterCount = 0;
                    foreach (var letter in wordObj)
                    {
                        if (letter.letter == letterInfo.letter)
                        {
                            letterCount++;
                        }
                    }
                    if (letterCount >= letterInfo.min && letterCount <= letterInfo.max)
                    {
                        ruleCount++;
                    }
                } 
                //Console.WriteLine(ruleCount);
                if (ruleCount==26)
                {
                    //Console.WriteLine(word);
                    NewWordList.Add(word);
                }
            }
            return FilterStage2(NewWordList, LetterInfoArray);
        }
        
        public static List<string> FilterStage2(List<string> wordList, LetterInfo[] LetterInfoArray)
        {
            //Console.WriteLine();
            //Console.WriteLine("starting stage 2");
            List<string> NewWordList = new List<string>();
            foreach (var word in wordList)
            {
                int totalMust = 0;
                int countMust = 0;
                foreach (var ltrObj in LetterInfoArray)
                {
                    foreach (int must in ltrObj.mustBeArray)
                    {
                        totalMust++;
                        if (word[must]==ltrObj.letter)
                        {
                            countMust++;
                        }
                    }
                }
                if (totalMust==countMust)
                {
                    //Console.WriteLine("added " + word);
                    NewWordList.Add(word);
                }
                //Console.WriteLine(word);

            }
            return FilterStage3(NewWordList, LetterInfoArray);
        }
        public static List<string> FilterStage3(List<string> wordList, LetterInfo[] LetterInfoArray) //checks if in the word it has any yellow letters that cant be in that place
        {
            //Console.WriteLine();
            //Console.WriteLine("starting stage 3");
            List<string> NewWordList = new List<string>();
            int ruleCount = 0;
            foreach (var word in wordList)
            {
                ruleCount = 0;
                LetterInfo[] wordObj = ConvertWord(word, LetterInfoArray);
                for (int i = 0; i < 5; i++)
                {
                    int cantLetters = 0;
                    foreach (var cant in wordObj[i].cannotBeArray)
                    {
                        if (i == cant)
                        {
                            //Console.WriteLine("yellow letter in wrong place");
                            cantLetters++;
                        }
                    }
                    if (cantLetters>0)
                    {
                        ruleCount++;
                        //Console.WriteLine(word);
                    }

                }
                //Console.WriteLine(ruleCount);
                if (ruleCount == 0)
                {
                    //Console.WriteLine(word);
                    NewWordList.Add(word);
                }
            }
            return NewWordList; //return Filterstage4
        }
        
        public static List<string> EfficientFilterWordList(List<string> list1, LetterInfo[] LetterInfoArray)
        {
            List<string> final = FilterStage1(list1, LetterInfoArray);
            //Console.WriteLine($"Possible Words: {final.Count}");
            if (final.Count==1)
            {
                Console.WriteLine(final[0]);
            }
            else
            {
                foreach (var item in final)
                {
                    //Console.WriteLine(item);
                }
            }
            return final;
        }
            
        public static LetterInfo[] ConvertWord(string word, LetterInfo[] infoArray)
        {
            LetterInfo[] wordArray = new LetterInfo[5];
            for (int i = 0; i < 5; i++)
            {
                foreach (var item in infoArray)
                {
                    if (item.letter == word[i])
                    {
                        wordArray[i] = item;
                    }
                }
            }
            return wordArray;
        }
        public static LetterInfo[] UpdateLetterInfo(LetterInfo[] current, GivenLetterInfo[] wordleOutput) //could be made more efficient by only looping through the givenletterinfo
        {
            LetterInfo[] NewLetterInfoArray = new LetterInfo[26]; //need to add to this array
            int[] colourcounts = new int[3];
            //update each letters max and min values
            for (int f = 0; f < 26; f++)
            {
                //currentletter
                LetterInfo currentInfo = current[f];
                // default values (letter, min = 0, max = 3, colour = 0(unknown), cant = empty, must = empty)
                //rule 3
                //grey count
                colourcounts[0] = 0; colourcounts[1] = 0; colourcounts[2] = 0;
                bool isIN = false;
                //green, yellow, grey - Might make it quicker to have a count for each of how many of that letter is green/yellow/grey
                for (int i = 0; i < 5; i++)//loop through current colours
                {
                    GivenLetterInfo currentPair = wordleOutput[i];
                    if (currentInfo.letter == currentPair.letter)
                    {
                        isIN = true;
                        //Console.WriteLine(currentPair.letter);
                        //Console.WriteLine(currentPair.colour);
                        if (currentPair.colour == '1')
                        {
                            //Console.WriteLine("green");
                            currentInfo.AddMustIndex(i);
                            //currentInfo.mustBeArray[colourcounts[0]] = i; //adds to the mustbearray the must be position
                            colourcounts[0] += 1;
                        }
                        if (currentPair.colour == '2')
                        {
                            //Console.WriteLine("yellow");
                            currentInfo.AddCantIndex(i);
                            //currentInfo.cannotBeArray[colourcounts[1]] = i; //adds the yellow index to the cannot be position
                            colourcounts[1] += 1;
                        }
                        if (currentPair.colour == '3')
                        {
                            //Console.WriteLine("grey");
                            colourcounts[2] += 1;
                        }
                    }

                }


                // set the values only if that letter was in
                if (isIN) {
                    //Console.WriteLine("yep");
                    currentInfo.SetMin(colourcounts[0] + colourcounts[1]); //minimum is always the amount of yellows +greens
                    if (colourcounts[0] + colourcounts[1] == 0 && colourcounts[2] > 0) //maximum is 0 if there are greys with no yellow or greens
                    {
                        currentInfo.SetMax(0);
                    }
                    if (colourcounts[0] + colourcounts[1] > 0 && colourcounts[2] > 0) //maximum is just amount of yellows + greens if there are greys
                    {
                        //Console.WriteLine("green and greys");
                        //Console.WriteLine(colourcounts[0] + colourcounts[1]);
                        int temp = colourcounts[0] + colourcounts[1];
                        //Console.WriteLine(temp);
                        currentInfo.SetMax(temp);
                    }
                    //Console.WriteLine($"finished {currentInfo.letter}");
                    //currentInfo.Display();
                }
                NewLetterInfoArray[f] = currentInfo;

            }
            return NewLetterInfoArray;
        }
        public static void AskForWord()
        {
            Console.WriteLine("Word Inputted: ");
        }
        public static char[] GetWordleOutput()
        {
            char[] colours = new char[5];
            Console.WriteLine("Enter a string corresponding to the colours wordle returned");
            Console.WriteLine("e.g. 12333 for green yellow black black black");
            string inp = Console.ReadLine();
            for (int i = 0; i < 5; i++)
            {
                colours[i] = inp[i];
            }
            return colours;
        }
        public static string GetMainMenuChoice()
        {
            string Choice;
            Choice = Console.ReadLine();
            Console.WriteLine();
            return Choice;
        }
        public static List<string> ConvertTxt(string filepath) {
            string line;
            List<string> LargeList = new List<string>();
            try
            {
                StreamReader sr = new StreamReader(filepath);
                line = sr.ReadLine();
                while (line != null)
                {
                    LargeList.Add(line);
                    line = sr.ReadLine();//next line
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            finally
            {
                Console.WriteLine("Executing final block.");
            }
            return LargeList;
        }
        
    }
    class LetterInfo : Letter
    {
        public int min;
        public int max;//grey = 3, yellow = 2, green = 1, unknown = 0 // remove colour.
        public List<int> mustBeArray = new List<int>();
        public List<int> cannotBeArray = new List<int>();
        public LetterInfo(char l, int minimum, int maximum, List<int> cant, List<int> must)
        {
            letter = l;
            min = minimum;
            max = maximum;
            mustBeArray = must;
            cannotBeArray = cant;
            if (maximum>5)
            {
                max = 5;
            }
            if (min<0)
            {
                min = 0;
            }
        }
        public void SetMin(int mn) { //transubstantiation
            min = mn;
        }
        public void SetMax(int mx)
        {
            max = mx;
        }
        public void AddCantIndex(int i)
        {
            bool allow = true;
            foreach (var item in cannotBeArray)
            {
                if (i==item)
                {
                    allow = false;
                }
            }
            if (allow) { cannotBeArray.Add(i); }

        }
        public void AddMustIndex(int i)
        {
            bool allow = true; //realised I needed to add no duplication bit
            foreach (var item in mustBeArray)
            {
                if (i == item)
                {
                    allow = false;
                }
            }
            if (allow) { mustBeArray.Add(i); }
        }
        public void RemoveMustItem(int i)
        {
            mustBeArray.Remove(i);
        }
        public void Display()
        {
            string muststr ="";
            string cantstr ="";
            foreach (var item in mustBeArray)
            {
                muststr += item;
            }
            foreach (var item in cannotBeArray)
            {
                cantstr += item;
            }
            Console.WriteLine($"{letter} : min {min}, max {max}, must {muststr}, cant {cantstr}");
        }
    }

    class GivenLetterInfo : Letter //try adding inheritance as is very similar to "LetterInfo"
    {
        public char colour; //grey = 3, yellow = 2, green = 1, unknown = 0
        public GivenLetterInfo(char l, char col)
        {
            letter = l;
            colour = col;
        }
    }
    abstract class Letter
    {
        public char letter;
    }
}


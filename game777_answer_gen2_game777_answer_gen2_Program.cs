using game777_answer_gen2.utils;
using System.Text.Json;
using System.Linq;
using System.Diagnostics;

namespace _777game_Algorithm_Answer_gen //THIS IS TERRRRIBBBBLE CODE. WE MADE AN ALGORITHM TO SOLVE path between 2 numbers (function gen777) then we brute force the solver
    //to create questions as cristo's dad ben said... just do 7 random operations on numbers. HAHAHA you over complicate things to much. WTF you fricking idiot.
{
    class Program //Could this be a theorum. Like. There are no anagrammatical answers of a fixed length or less
    {//another option is that it could tell you how many possible paths there are and you have to find them all.
        static void Main(string[] args) //decision to be made... exact number of operations to use being 7 or no limits but answers are smaller. OR we ditch the perfect number of possibilities
        {
            //debugging
            string[] debugAnswerSet = { "+++222^", "++^", "22++2+^" };
            Console.WriteLine(Anagram.isAnagram(debugAnswerSet[0], debugAnswerSet[1]));
            char[] operators2 = { '^', '2', '+', '-' };
            List<string> testl = gen777(6, 203, operators2, 7, 0);
            foreach (var item in testl)
            {
                Console.WriteLine(item);
            }
            Question777 testQuestion = new Question777(6, 203, testl.ToArray());
            List<Question777> testList = new List<Question777>();
            testList.Add(testQuestion);
            List<Question777> testList777 = chooseRandomAnswers(testList, 7, 2, 6);
            Console.WriteLine(testList777.Count);
            foreach (var critem in testList777) {
                critem.Display();
            }
            Stopwatch stopwatch = new Stopwatch();
            Console.ReadLine();
            Console.WriteLine("777 generator is generating \n\n Please wait patiently..."); //Is the string gen method valid?
            stopwatch.Start();
            int startMin = 1;
            int startMax = 7;
            int targetMin = 25;
            int targetMax = 777;
            int possibilites = 0;
            char[] operators = { '^', '2', '+', '-' };
            int maxPathLength = 7;
            //int minPathLength = 5;


            List<Question777> questions = gen777Questions(startMin, startMax, targetMin, targetMax, possibilites, operators, maxPathLength);
            stopwatch.Stop();
            questions = chooseRandomAnswers(questions, maxPathLength, 1, 6);
            //questions.Sort(delegate (Question777 x, Question777 y)
            //{
            //    return x.operationPaths.Length.CompareTo(y.operationPaths.Length);
            //});
            Shuffle(questions);

            //before we put into json we need to have it in the same format as the svelte object.
            // with startvalue and targetvalue and then a trymap...
            List<SvelteQuestionClass> svelteList = new List<SvelteQuestionClass>();
            foreach (Question777 q in questions)
            {
                svelteList.Add(new SvelteQuestionClass(q, operators));
            }
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonStringProper = JsonSerializer.Serialize(svelteList, options);
            string jsonString = JsonSerializer.Serialize(questions, options);

            // Write the JSON string to a file
            File.WriteAllText("questions.json", jsonStringProper);
            File.WriteAllText("questionsWithPaths.json", jsonString);

            Console.WriteLine("List of questions has been successfully written to questions.json");
            Console.WriteLine();
            Console.WriteLine($"{questions.Count} questions generated with these rules:");
            Console.WriteLine($"start range: {startMin}, {startMax}\ntarget range: {targetMin}, {targetMax}\nno. of possible solutions: {possibilites}\nmaximum path length: {maxPathLength}");
            for (int t = 0; t < questions.Count; t++)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.Write((t + 1) + ".    ");
                questions[t].Display();
            }

            Console.WriteLine();
            Console.WriteLine($"It took {stopwatch.ElapsedMilliseconds /1000} seconds to generate these answers.");
            //gen777(1, 69); //add a validation into gen so that opPaths that end with +- or -+ are not OK.
        }
        static List<Question777> gen777Questions(int startMin, int startMax, int targetMin, int targetMax, int possibilities, char[] ops, int maxPathLength)
        {
            List<Question777> validQuestions = new List<Question777>();
            for (int i = startMin; i <= startMax; i++)
            {
                for (int f = targetMin; f <= targetMax; f++)
                {
                    List<string> currentSet = gen777(i, f, ops, maxPathLength, possibilities);
                    char[] nchars = { '^', '2', '+', '-' };
                    currentSet = RemoveAnswersWithoutNeccessaryChars(currentSet.ToArray(), nchars);
                    bool validAnswerSet = validateAnswerSet(currentSet.ToArray());
                    if (possibilities == 0)
                    {
                        if (validAnswerSet)
                        {
                            Question777 validQ = new Question777(i, f, currentSet.ToArray());
                            validQuestions.Add(validQ);
                        }
                    }
                    else if (currentSet.Count == possibilities && validAnswerSet)
                    {
                        Question777 validQ = new Question777(i, f, currentSet.ToArray());
                        validQuestions.Add(validQ);
                    }
                }
            }

            return validQuestions;
        }

        static List<string> gen777(int startValue, int targetValue, char[] ops, int maxPathLength, int maxPossibilities)
        {
            char[] operations = ops;
            int length = maxPathLength;
            List<string> permutations = PermutationGenerator.GeneratePermutations(operations.ToList<char>(), length);
            //systematically go through each option to find a list of lists of operations that lead to the targetvalue
            //Random rnd = new Random();
            //first it needs to find a way to get the answer in exactly 7 operations. Then it should check if you can get the answer in 6 other different ways.
            int paths = 0;
            List<string> correctPaths = new List<string>();
            bool enough = false;
            foreach (string perm in permutations)
            {
                if (applyOperations(startValue, perm) == targetValue)
                {
                    correctPaths.Add(perm);
                    paths++;
                    if (paths == maxPossibilities)
                    {
                        break;
                    }
                }
            }
            //Console.WriteLine(paths + " possible paths");
            //foreach (var item in correctPaths)
            //{
            //    displayOperationPath(item);
            //}
            return correctPaths;
        }
        static int applyOperations(int startValue, string operationString)
        {
            int currentValue = startValue;
            foreach (char op in operationString)
            {
                if (currentValue == doOperation(op, currentValue)) //consequence square thing.
                {
                    return 0;
                }
                currentValue = doOperation(op, currentValue);
            }
            return currentValue;
        }
        
        static char randomOperation()
        {
            char[] operations = { '^', '2', '+', '-' };
            Random rnd = new Random();
            return operations[rnd.NextInt64(0, operations.Length)];
        }
        static int doOperation(char op, int currentValue)
        {
            if (op == '^')
            {
                return currentValue * currentValue;
            }
            if (op == '2')
            {
                return currentValue * 2;
            }
            if (op == '+')
            {
                return currentValue + 1;
            }
            if (op == '-')
            {
                return currentValue - 1;
            }
            return 123;
        }
        static List<string> RemoveAnswersWithoutNeccessaryChars(string[] operationPaths, char[] neccessaryOperators)
        {
            List<string> prunedAnswerSet = new List<string>();
            foreach (string path in operationPaths)
            {
                int count = 0;
                foreach (char op in neccessaryOperators)
                {
                    if (path.Contains(op))
                    {
                        count++;
                    }
                }
                if (count== neccessaryOperators.Length)
                {
                    prunedAnswerSet.Add(path);
                }
            }
            return prunedAnswerSet;
        }
        static bool validateAnswerSet(string[] operationPaths)
        {
            //find out if all the answers are anagrams of eachother.
            string chosen = "";
            if (operationPaths.Length > 0)
            {
                chosen = operationPaths[operationPaths.Length - 1];//final one in array.
            }
            else
            {
                return false;
            }
            for (int i = 0; i < operationPaths.Length -1; i++) //-1 so it doesn't check against the one that set the dictionary
            {
                bool con = consequentialChecker(operationPaths[i]);
                bool ana = Anagram.isAnagram(operationPaths[i], chosen);
                if (!con) //is the current answer an anagram of the last answer?) //could add and !ana but not enough answers when that is true;
                {
                    return false;
                }
            }
            return true;
        }

        static bool consequentialChecker(string operationPath) //if it is inconsequential it returns false;
        {
            for (int i = 0; i < operationPath.Length - 1; i++)
            {
                if ((operationPath[i] == '+' && operationPath[i + 1] == '-') || (operationPath[i] == '-' && operationPath[i + 1] == '+'))
                {
                    return false; //f
                }
            }
            return true;
        }
        static void displayOperationPath(string operationPath)
        {
            Console.WriteLine();
            Console.WriteLine();
            foreach (var item in operationPath)
            {
                Console.Write(item.ToString() + " => ");
            }
        }
        class SvelteQuestionClass
        {
            public int startValue { get; set; }
            public int targetValue { get; set; }
            public TryMap tryMap { get; set; }

            public SvelteQuestionClass(Question777 question, char[] characters)
            {
                startValue = question.startValue;
                targetValue = question.targetValue;
                tryMap = new TryMap(); // Initialize the TryMap object

                // Assuming operationPaths is a List of strings where each string represents a path
                if (question.operationPaths != null && question.operationPaths.Length > 0)
                {
                    var path = question.operationPaths[0]; // Using the first path as an example
                    tryMap.Square = path.Count(c => c == '^');
                    tryMap.Double = path.Count(c => c == '2');
                    tryMap.Increment = path.Count(c => c == '+');
                    tryMap.Decrement = path.Count(c => c == '-');
                }
            }
        }
        class Question777
        {
            public int startValue { get; set; }
            public int targetValue { get; set; }
            public string[] operationPaths { get; set; }

            public Question777(int startV, int targetV, string[] operationP)
            {
                startValue = startV;
                targetValue = targetV;
                operationPaths = operationP;
            }

            public void Display()
            {
                Console.WriteLine($"{startValue}, {targetValue}: ");
                foreach (var operationP in operationPaths)
                {
                    displayOperationPath(operationP);
                }
            }
            public string getRandomOperationPath()
            {
                Random r = new Random();
                string chosen = operationPaths[r.Next(operationPaths.Length - 1)];
                //while (chosen.Length != answerLength)
                //{
                //    chosen = operationPaths[r.Next(operationPaths.Length - 1)];
                //}
                return chosen;
            }
            public string getFirstOperationPathWithLength(int length)
            {
                for (int i = 0; i < operationPaths.Length; i++)
                {
                    if (operationPaths[i].Length == length)
                    {
                        return operationPaths[i];
                    }
                }
                return null;
            }
         
        }
        static List<Question777> chooseRandomAnswers(List<Question777> answerSet,int rootPathLength, int noMoreAnswers, int minMoreAnswerPathLength)
        {
            //pick a random answer with at most 'x' more shorter or equal length answers.
            List<Question777> pruned = new List<Question777>();
            foreach (var question in answerSet)
            {
                List<string> newOperationsPaths = new List<string> { question.getFirstOperationPathWithLength(rootPathLength)};
                
                int count = 0;
                int i = 0;
                bool tooManyExtraPaths = false;
                if (newOperationsPaths[0] != null)
                {
                    while (i < question.operationPaths.Length) //bug is here. RN it says 6 to 203 with trymap of 2--^+2+ can't also have -2^++2-
                    {
                        if (question.operationPaths[i] != newOperationsPaths[0])
                        {
                            if (Anagram.isAnagram(question.operationPaths[i], newOperationsPaths[0]) && question.operationPaths[i].Length >= minMoreAnswerPathLength)
                            {

                                newOperationsPaths.Add(question.operationPaths[i]);
                                count++;
                                if (count >= noMoreAnswers)
                                {
                                    tooManyExtraPaths = true;
                                }
                            }
                        }
                        i++;
                    }
                    if (!tooManyExtraPaths)
                    {
                        question.operationPaths = newOperationsPaths.ToArray();
                        pruned.Add(question);
                    }
         
                }
            }
            return pruned;
        }
        static void Shuffle<T>(List<T> list)
        {
            Random random = new Random();
            int n = list.Count;
            for (int i = n - 1; i > 0; i--)
            {
                // Select a random index from 0 to i
                int j = random.Next(0, i + 1);

                // Swap elements at positions i and j
                T temp = list[i];
                list[i] = list[j];
                list[j] = temp;
            }
        }
        public class TryMap
        {
            public int Square { get; set; }
            public int Double { get; set; }
            public int Increment { get; set; }
            public int Decrement { get; set; }
        }

    }
}


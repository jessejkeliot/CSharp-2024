namespace Conumble_Answer_Generator;
class Program
{
    static void Main(string[] args)
    {
        char[] operations = { '^', '2', '+', '-' };
        List<Question777> qs = generateQuestions(100, 1, 7, 25, 140,1 ,operations);
    }
    static List<Question777> generateQuestions(int numberOfQuestions, int minStart, int maxStart, int minTarget, int maxTarget, int numberOfSmallerSolutions, char[] operators)
    {
        List<Question777> qs = new List<Question777>();
        return qs;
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
    static char randomOperation(char[] operators)
    {
        Random rnd = new Random();
        return operators[rnd.NextInt64(0, operators.Length)];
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


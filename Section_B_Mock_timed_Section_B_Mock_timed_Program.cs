namespace Section_B_Mock_timed;

class Program
{
    static void Main(string[] args)
    {
        bool valid = false;
        while (!valid)
        {
            Console.WriteLine("Please enter a string to validate");
            string uinput = Console.ReadLine();
            valid = isValid(uinput);
            Console.WriteLine("It is "+ valid + " that this is a valid string;");
        }
    }

    static bool isValid(string s) {
        if(s.Length >=5 && s.Length <= 7)
        {
            if (s.ToUpper() == s)
            {
                List<char> clist = new List<char>();
                int count = 0;
                foreach (var character in s)
                {
                    count += Convert.ToInt16(character);
                    if (!clist.Contains(character))
                    {
                        clist.Add(character);
                    }
                }
                if (clist.Count == s.Length && count >= 420 && count <= 600)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        return false;
    }
}
//eaasy 10 minutes.


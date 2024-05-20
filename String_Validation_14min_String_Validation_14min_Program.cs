namespace String_Validation_14min;

class Program
{
    static void Main(string[] args)
    {
        bool valid = false;
        while(!valid){


            Console.WriteLine("Enter Valid String");
            string a = Console.ReadLine();
            valid = Validate(a);
        }
        Console.WriteLine("Valid!");
    }
    static bool Validate(string s)
    {
        if (s.Length >=5 && s.Length <=7)
        {
            if (s.ToUpper() == s)
            {
                string pl = "";
                foreach (var item in s)
                {
                    if (!pl.Contains(item))
                    {
                        pl += item;
                    }
                }
                if (pl == s)
                {
                    int count = 0;
                    foreach (var item in s)
                    {
                        count += Convert.ToInt16(item);
                    }
                    if (count>= 420 && count<= 600)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        return false;
    }
}



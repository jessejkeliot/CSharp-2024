using System;
using System.Collections.Generic;

bool valid = false; while (!valid)
{
    Console.WriteLine("Please enter a string"); string userString = Console.ReadLine();
    valid = CheckThis(userString);
    Console.WriteLine(valid);
}
static bool CheckThis(string str)
{
    //one
    if (str.Length < 5 || str.Length > 7)
    {
        return false;
    }
    //two
    if (str.ToUpper() != str)
    {
        return false;
    }
    //three
    List<char> threelist = new List<char>();
    int count = 0;
    for (int i = 0; i < str.Length; i++)
    {
        if (!threelist.Contains(str[i]))
        {
            threelist.Add(str[i]);
        }
        count += Convert.ToInt32(str[i]);
    }
    if (threelist.Count != str.Length)
    {
        return false;
    }
    //four
    if (count < 420 || count > 600)
    {
        return false;
    }
    return true;
}
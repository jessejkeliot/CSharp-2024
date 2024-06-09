using System.Collections.Generic;

namespace Sorts_of_Lists;

class Program
{
    static void Main(string[] args)
    {
        List<int> l1 = createRandomList(50000);
        List<int> l2 = new List<int>{98, 2, 56, 43, 29, 11, 32, 52 ,58, 433, 277, 12, 17, 98, 41, 400, 544, 1, 222, 34, 56, 877, 165, 138, 374, 326, 177, 355, 111};
        List<int> l3 = bubbleSort(l1);
        foreach (var item in l3)
        {
            Console.WriteLine(item);
        }
    }
    static List<int> createRandomList(int n)
    {
        Random r = new Random();
        List<int> rList = new List<int>();
        int max = 5000;
        for (int i = 0; i < n; i++)
        {
            rList.Add(Convert.ToInt16(r.NextInt64(max)));
        }
        return rList;
    }

    static List<int> bubbleSort(List<int> ulist)
    {
        int n = ulist.Count - 1;
        int count = 0;
        bool swapdone = true;
        while (count < n && swapdone)
        {
            swapdone = false;
            for (int i = 0; i < n - count; i++)
            {
                if (ulist[i] > ulist[i+1])
                {
                    int temp = ulist[i];
                    ulist[i] = ulist[i + 1];
                    ulist[i + 1] = temp;
                    swapdone = true;
                }
            }
            count++;
        }
        return ulist;
    }

    static List<List<int>> divide(List<int> f)
    {
        List<List<int>> div = new List<List<int>>();
        for (int i = 0; i < f.Count; i++)
        {
            List<int> h = new List<int> { f[i] };
            div.Add(h);
        }

        return div;
    }
}


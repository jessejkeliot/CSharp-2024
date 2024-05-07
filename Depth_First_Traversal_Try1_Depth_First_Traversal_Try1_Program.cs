using System;
using System.Collections.Generic;
using System.Drawing;

namespace Depth_First_Traversal_Try1
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<char, List<char>> testgraph = new Dictionary<char, List<char>>
            {
                { 'A', new List<char> { 'B', 'D', 'E' } },
                { 'B', new List<char> { 'A', 'C', 'D' } },
                { 'C', new List<char> { 'B', 'G' } },
                { 'D', new List<char> { 'A', 'B' , 'E' ,'F' } },
                { 'E', new List<char> { 'A', 'D' } },
                { 'F', new List<char> { 'D' } },
                { 'G', new List<char> { 'C' } }
            };
            List<char> testvisited = new List<char>();

            //dft
            List<char> dftList = dft(testgraph, 'A', testvisited);
            foreach (var item in dftList)
            {
                Console.Write(item + ", ");
            }

            //bft
            Console.WriteLine();
            List<char> bftList = bft(testgraph, 'A');
            foreach (var item in bftList)
            {
                Console.Write(item + ", ");
            }
        }
        static List<char> dft(Dictionary<char, List<char>> graph, char startNode, List<char> visited)
        {
            visited.Add(startNode);
            Console.WriteLine("Visited: " + startNode);
            foreach (var item in graph[startNode])
            {
                if (!visited.Contains(item))
                {
                    dft(graph, item, visited);
                }
            }
            return visited;
        }
        static List<char> bft(Dictionary<char, List<char>> graph, char startNode)
        {
            List<char> visited = new List<char>();
            List<char> toVisit = new List<char> { startNode};
            while (toVisit.Count!=0)
            {
                char current = toVisit[0];
                toVisit.RemoveAt(0);
                visited.Add(current);
                foreach (var item in graph[current])
                {
                    if (!visited.Contains(item) && !toVisit.Contains(item))
                    {
                        toVisit.Add(item);
                    }
                }
            }
            return visited;
        }
        static List<char> bft2(Dictionary<char, List<char>> graph, char startNode)
        {
            List<char> toVisit = new List<char>(startNode);
            List<char> visited = new List<char>();

            while (toVisit.Count != 0)
            {
                char current = toVisit[0];
                toVisit.RemoveAt(0);
                visited.Add(current);
                foreach (var item in graph[current])
                {
                    if (!visited.Contains(item) && !toVisit.Contains(item))
                    {
                        toVisit.Add(item);
                    }
                }
            }
            return visited;
        }
        static List<char> bft3(Dictionary<char, List<char>> graph, char start)
        {
            List<char> toVisit = new List<char>{start};
            List<char> visited = new List<char>();

            while (toVisit.Count!=0)
            {
                char current = toVisit[0];
                visited.Add(current);
                Console.WriteLine(current);
                toVisit.RemoveAt(0);
                foreach (var item in graph[current])
                {
                    toVisit.Add(item);
                }
            }
            return visited;
        }
    }
}


using System;

namespace HW1
{
    static class NumberList
    {
        // main method, gets input from user and parses it
        public static void Main(string[] args)
        {
            Console.Write("Enter numbers from 0-100 separated by spaces: ");
            var input = Console.ReadLine();
            if (input == null)
            {
                return;
            }
            // here we need to convert the string into arr of strings, and then into an arr of ints
            var inputArr = Array.ConvertAll(input.Split(" "), int.Parse);
            var tree = new BinarySearchTree();
            // add each int into the BST
            foreach (var i in inputArr)
            {
                tree.Insert(i);
            }
            tree.Print();
            tree.PrintStatistics();
            Console.WriteLine("Done");
        }
    }
}
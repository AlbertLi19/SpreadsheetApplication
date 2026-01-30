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

        // testing helper method
        // we are assuming the input from the user is valid, 0-100 and not empty
        private static void Testing()
        {
            BinarySearchTree tree = new BinarySearchTree();
            tree.Insert(10);
            tree.Insert(10); // test duplicate
            tree.Print(); // expect only one node
            tree.PrintStatistics(); // expect only one node, one level
            tree.Insert(5); // testing insert left
            tree.Print();
            tree.Insert(15); // testing insert right
            tree.Print();
            tree.Insert(15);
            tree.Print(); // testing duplicate in child
            BinarySearchTree tree2 = new BinarySearchTree();
            tree2.Insert(60);
            tree2.Insert(60);
            tree2.Insert(50);
            tree2.Insert(40);
            tree2.Insert(30);
            tree2.Insert(30);
            tree2.Insert(20);
            tree2.Print(); // expect 20, 30, 40, 50, 60
            tree2.PrintStatistics(); // expect 5 nodes and levels

        }
    }
}
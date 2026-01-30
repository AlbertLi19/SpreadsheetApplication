namespace HW1;

public class BinarySearchTree
{
    // Root node of the BST, initialized to null
    private BinarySearchTreeNode? _root;

    // insert a value into the BST, guaranteeing no duplicates
    public void Insert(int value)
    {
        _root = InsertRecursive(_root, value);
    }

    // recursive helper method to find the spot to insert a new node with given value
    private static BinarySearchTreeNode InsertRecursive(BinarySearchTreeNode? node, int value)
    {
        if (node == null) // once the previous node was a leaf node, the current node is null, insert new node there
        {
            return new BinarySearchTreeNode(value);
        }
        // insert on left or right subtree depending on whether val is larger or smaller than node value
        if (value < node.Val)
        {
            node.Left = InsertRecursive(node.Left, value);
        }
        else if (value > node.Val)
        {
            node.Right = InsertRecursive(node.Right, value);
        }
        // do nothing if value == nod.Val, since we ignore duplicates
        return node;
    }
    
    // Prints the tree in order
    public void Print()
    {
        Console.Write("Tree Contents: ");
        PrintRecursive(_root);
    }

    // recursive helper method to recursively print the tree inorder (sorted)
    private static void PrintRecursive(BinarySearchTreeNode? node)
    {
        if (node == null)
        {
            return;
        }
        // need to print inorder to get the sorted list
        PrintRecursive(node.Left);
        Console.Write(node.Val + " ");
        PrintRecursive(node.Right);
    }
    
    // Prints all the statistics about the BST
    public void PrintStatistics()
    {
        Console.WriteLine("\nTree Statistics:");
        int numNodes = this.Count();
        int numLevels = this.NumLevels();
        Console.WriteLine("Number of Nodes: " + numNodes);
        Console.WriteLine("Number of Levels: " + numLevels);
        Console.WriteLine("Min number of Levels that a tree with " 
         + numNodes + " nodes could have: " + MinLevels(numNodes));
    }


    // gets the number of nodes in the tree
    private int Count()
    {
        return CountRecursive(_root);
    }

    // recursive helper method to count each node in tree
    private int CountRecursive(BinarySearchTreeNode? node)
    {
        if (node == null)
        {
            return 0;
        }
        // adds the count for the subtrees
        return 1 + CountRecursive(node.Left) + CountRecursive(node.Right);
    }

    
    // gets the number of levels in the tree
    private int NumLevels()
    {
        return NumLevelsRecursive(_root);
    }

    // recursive helper method to get num levels
    private static int NumLevelsRecursive(BinarySearchTreeNode? node)
    {
        if (node == null)
        {
            return 0;
        }
        int left = NumLevelsRecursive(node.Left);
        int right = NumLevelsRecursive(node.Right);
        // if left subtree longer use left, else use right
        if (left > right)
        {
            return 1 + left;
        }
        else
        {
            return 1 + right;
        }
    }

    // method to get min number of levels based on a set number of nodes
    private static int MinLevels(int numNodes)
    {
        // we know that at 2^0 nodes, the number of levels increases, at 2^1 nodes, 
        // the number of levels increases, at each 2^k where k is an int, the number of
        // levels increases. Therefore, we need to find the smallest k such that 2^k 
        // is still bigger than the number of nodes, and k is an integer. We can do this
        // by taking the log base 2 of the number of nodes, truncating the decimal, and 
        // adding one.
        return (int)Math.Floor(Math.Log(numNodes, 2)) + 1;
    }
    
    
}
namespace HW1;

public class BinarySearchTree
{
    // Root node of the BST, initialized to null
    private BinarySearchTreeNode? root = null;

    // insert a value into the BST, guaranteeing no duplicates
    public void Insert(int value)
    {
        root = InsertRecursive(root, value);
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
        PrintRecursive(root);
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
        
    }


    // gets the number of nodes in the tree
    private int NumNodes()
    {
        return 0;
    }

    
    // gets the number of levels in the tree
    private int NumLevels()
    {
        return 0;
    }
    
    // gets the minimum levels that the tree could have given the 
    // number of nodes in the tree
    private int MinLevels()
    {
        return 0;
    }
    
    
}
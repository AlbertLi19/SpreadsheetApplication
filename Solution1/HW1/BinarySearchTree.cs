namespace HW1;

public class BinarySearchTree
{
    // Root node of the BST, initialized to null
    private BinarySearchTreeNode? root = null;

    // insert a value into the BST, guaranteeing no duplicates
    public void Insert(int value)
    {
        InsertRecursive(root, value);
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

    // Prints all the statistics about the BST
    public void PrintStatistics()
    {
        
    }

    // Prints the tree in order
    public void Print()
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
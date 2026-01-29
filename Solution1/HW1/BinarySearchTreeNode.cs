namespace HW1;

public class BinarySearchTreeNode(int newVal)
{
    // int value between 0 and 100 stored in node
    public int Val { get; set; } = newVal;

    // left child of current node
    public BinarySearchTreeNode? Left { get; set; } = null;

    // right child of current node
    public BinarySearchTreeNode? Right { get; set; } = null;

}
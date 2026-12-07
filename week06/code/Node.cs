using System.Globalization;

public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // TODO Start Problem 1
        if (value == Data)  //equal values are ignored
            return;

        if (value < Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // TODO Start Problem 2
        if(value == Data)
            return true; //if vlaue matches this node return true
        if(value < Data)
            return Left != null && Left.Contains(value);

        return Right !=null && Right.Contains(value);
    }

    public int GetHeight()
    {
        // TODO Start Problem 4
        // missing child bas no hight
        int leftHeight = 0;
        int rightHeight = 0;

        if(Left != null)//if left child get height
        {
            leftHeight = Left.GetHeight();
        }
        if(Right != null)//if right child get height
        {
            rightHeight = Right.GetHeight();
        }
        if(leftHeight > rightHeight)
        {
            return leftHeight + 1; //if left bigger add 1 to leftHeight
        }
        else
        {
            return rightHeight + 1;//if right bigger add 1 to rightHeight
        }
    }
}
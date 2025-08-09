using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyTrees;

public class MyBinarySearchTree
{
    public class Node(int Value)
    {
        public int? _value;
        public Node? _left;
        public Node? _right;
        
    }
    private Node _root;

    public void Insert(int value)
    {
        var newNode = new Node(value);
        if (_root == null)
        {
            _root = newNode;
        }
        var current = _root;
        while (true)
        {
            if (current._value > value)
            {
                if (current._left == null)
                {
                    current._left = newNode;
                    break;
                }
                current=current._left;
            }
            else
            {
                if (current._right == null)
                {
                    current._right = newNode;
                    break;
                }
                current = current._right;
            }
        }
    }

    public string ToString(char separator = ' ')
    {
        var current = _root;
        var sb = new StringBuilder();
        while (current != null)
        {
            sb.Append(current._value is null ? "null" : $"{current._value} "+separator);
        }
        return sb.ToString();
    }
}
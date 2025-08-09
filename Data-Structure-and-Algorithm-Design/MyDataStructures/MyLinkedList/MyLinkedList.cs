using System.Diagnostics.CodeAnalysis;
using System.Drawing;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyLinkedList;

public class MyLinkedList<T>
{
    private Node<T> _head;
    private Node<T> _tail;
    public int Size { get; private set; } = 0;

    public void AddLast(T value)
    {
        var newNode = new Node<T>(value, null);
        if (_head == null)
        {
            _head = _tail = newNode;
            Size++;
            return;
        }
        
        _tail.Next = newNode;
        _tail = newNode;
        Size++;
    }

    public void AddFirst(T value)
    {
        var newNode = new Node<T>(value, null);
        if (_head == null)
        {
            _head = _tail = newNode;
            Size++;
            return;
        }
        newNode.Next = _head;
        _head = newNode;
        Size++;
    }

    public int IndexOf(T value)
    {
        var index = 0;
        var currentNode = _head;
        while (currentNode != null)
        {
            if(currentNode.Value.Equals(value))
                return index;
            index++;
            currentNode = currentNode.Next;
        }

        return -1;
    }

    public bool Contains(T value)
    {
       return IndexOf(value) != -1;
    }

    public void RemoveFirst()
    {
        if (_head == null)
        {
            throw new NullReferenceException("The list is empty. ");
        }
        if (_head == _tail)
        {
            _head = _tail = null;
            return;
        }
        var nextNode = _head.Next;
        _head.Next = null;
        _head = nextNode;
        Size--;
    }

    public void RemoveLast()
    {
        if (_head == null)
        {
            throw new NullReferenceException("The list is empty. ");
        }

        if (_head == _tail)
        {
            _tail = _head = null;
            return;
        }
        var currentNode = _head;
        while (currentNode != null)
        {
            if (currentNode.Next!.Equals(_tail))
            {
                currentNode.Next = null;
                _tail = currentNode;
                Size--;
                return;
            }
            currentNode = currentNode.Next;
        }

    }

    public T[] ToArray()
    {
        if (_head == null)
        {
            throw new NullReferenceException("The list is empty.");
        }
        var array = new T[Size];
        var currentNode = _head;
        for (var i = 0; i < Size && currentNode != null; i++)
        {
            array[i] = currentNode.Value;
            currentNode = currentNode.Next;
        }
        return array;
    }

    public void Reverse()
    {
        var previousNode = _head;
        var currentNode = _head.Next;
        _tail = _head;
        _tail.Next = null;
        while (currentNode != null)
        {
            var nextNode = currentNode.Next;
            currentNode.Next = previousNode;
            previousNode = currentNode;
            currentNode = nextNode;
        }
        _head = previousNode;
    }

    public T GetKthFromEnd(int k)
    {
        var firstNode = _head;
        var secondNode = _head;

        for (var i = 0; i < k -1; i++)
        {
            secondNode = secondNode.Next;
        }

        while (secondNode != _tail)
        {
            firstNode = firstNode.Next;
            secondNode = secondNode.Next;
        }
        return firstNode.Value;
    }
    // public string Print()
    // {
    //     var result = $"{_head.Value},";
    //     while (true)
    //     {
    //         result += $"{}"
    //     }
    // }
}
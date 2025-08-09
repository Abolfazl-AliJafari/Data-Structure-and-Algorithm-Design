using System.Text;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyStack;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyQueue;

public class MyQueueWithTwoStacks<T>(int baseLength)
{
    private MyStack<T> _writeStack = new MyStack<T>(baseLength);
    private MyStack<T> _readStack = new MyStack<T>(baseLength);
    
    public void Enqueue(T value)
    {
        _writeStack.Push(value);
    }

    public T Dequeue()
    {
        if (_readStack.IsEmpty())
        {
            if(_writeStack.IsEmpty())
                throw new InvalidOperationException("Queue is empty");
            var count = _writeStack.Count;
            for (var i = 0; i < count; i++)
            {
                _readStack.Push(_writeStack.Pop());
            }
        }
        return _readStack.Pop();
    }

    public T Peek()
    {
        return _readStack.Peek();
    }

    public bool IsEmpty()
    {
        return _readStack.IsEmpty()&& _writeStack.IsEmpty();
    }
    
    public string ToString(char separator)
    {
        var result = new StringBuilder();
        result.Append(_writeStack.ToString('|'));
        result.Append(_readStack.ToString('|'));
        return result.ToString();
    }
}
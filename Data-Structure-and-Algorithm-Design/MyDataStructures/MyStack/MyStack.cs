using System.Text;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyStack;

public class MyStack<T>(int baseLength)
{
    private MyDynamicArray<T> _array = new MyDynamicArray<T>(baseLength);
    public int Count { get; private set; } = 0;

    public void Push(T value)
    {
        _array.AddLast(value);
        Count++;
    }

    public T Pop()
    {
        var last = _array[Count - 1];
         _array.RemoveLast();
         Count--;
         return last;
    }
    
    public T Peek()
    {
        return _array[Count - 1];
    }

    public bool IsEmpty()
    {
        return Count == 0;
    }

    public string ToString(char separator)
    {
        var result = new StringBuilder();
        for (var i = 0; i < Count; i++)
        {
           result.Append(_array[i]+separator.ToString());
        }
        return result.ToString();
    }
}

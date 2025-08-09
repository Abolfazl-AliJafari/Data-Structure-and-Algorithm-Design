using System.Text;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyQueue;

public class MyQueue<T>(int baseLength)
{
    MyDynamicArray<T> _array = new MyDynamicArray<T>(baseLength);
    private int _lastIndex = 0;
    private int _firstIndex = 0;
    public void Enqueue(T value)
    {
        _array.AddLast(value);
        _lastIndex++;
    }

    public T Dequeue()
    {
        var current=_array[_firstIndex];
        _array[_firstIndex] = default!;
        _firstIndex++;
        return current;
    }

    public T Peek()
    {
        return _array[_firstIndex];
    }

    public bool IsEmpty()
    {
        return _firstIndex == _lastIndex;
    }
    
    public string ToString(char separator)
    {
        var result = new StringBuilder();
        for (var i = 0; i < _lastIndex; i++)
        {
            result.Append(_array[i]+separator.ToString());
        }
        return result.ToString();
    }
}
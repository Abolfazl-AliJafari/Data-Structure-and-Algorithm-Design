namespace Data_Structure_and_Algorithm_Design.MyDataStructures;

public class MyDynamicArray<T>(int length)
{
   
    private T?[] _array = new T[length];
    private int _index = 0;

    public new string ToString()
    {
        var result = "";
        for (var i = 0; i < _index; i++)
        {
            result += _array[i].ToString();
        }
        return result;
    }
    
    public void AddLast(T item)
    {
        if (_index == _array.Length)
        {
            var tempArray = new T[_array.Length * 2];
            for (var j = 0; j < _array.Length; j++)
            {
                tempArray[j] = _array[j];
            }
            _array = tempArray;
        }
        _array[_index] = item;
        _index++;
    }

    
    public void RemoveAt(int index)
    {
        if(index < 0 || index >= _index)
            throw new IndexOutOfRangeException();
        _array[index] = default(T);
        int temp;
        for (var i = index; i >= _index; i++)
        {
             _array[i] = _array[i+1];
        }
        _index--;
    }
    public void RemoveLast()
    {
        if(_array.Length == 0)
            throw new IndexOutOfRangeException();
        _array[_index-1] = default(T);
        _index--;
    }
    public int IndexOf(T item)
    {
        for (var i = 0; i < _index; i++)
        {
            if (item != null && item.Equals(_array[i]))
            {
                return i;
            }
        }
        return -1;
    }
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _index)
                throw new IndexOutOfRangeException();

            return _array[index];
        }
        set
        {
            if (index < 0 || index >= _index)
                throw new IndexOutOfRangeException();

            _array[index] = value;
        }
    }
}
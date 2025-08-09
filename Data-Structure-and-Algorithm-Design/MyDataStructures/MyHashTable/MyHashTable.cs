using Data_Structure_and_Algorithm_Design.MyDataStructures.MyLinkedList;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyHashTable;

public class MyHashTable<TKey, TValue>(int capacity)
{
    public class Entry<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
    }
    LinkedList<Entry<TKey,TValue>>[] _buckets = new LinkedList<Entry<TKey,TValue>>[capacity];


    public void Put(TKey key, TValue value)
    {
        var index = Hash(key);
        if(_buckets[index] == null)
            _buckets[index] = new LinkedList<Entry<TKey,TValue>>();
        var bucket = _buckets[index];
        foreach (var item in bucket)
        {
            if (item.Key!.Equals(key))
            {
                item.Value = value;
                return;
            }
        }
        _buckets[index].AddLast(new Entry<TKey, TValue> { Key = key, Value = value });
    }

    public TValue? Get(TKey key)
    {
        var index = Hash(key);
        var bucket = _buckets[index];
        if (bucket != null)
        {
            foreach (var item in bucket)
            {
                if(item.Key!.Equals(key))
                    return item.Value;
            }
        }
        return default;
    }

    public void Remove(TKey key)
    {
        var index = Hash(key);
        var bucket = _buckets[index];
        if (bucket != null)
        {
            foreach (var item in bucket)
            {
                if (item.Key!.Equals(key))
                {
                    item.Key = default!;
                    item.Value = default!;
                    return;
                }
                    
            }
        }
        throw new KeyNotFoundException();
    }
    public int Hash(TKey key)
    {
        return key.GetHashCode()%capacity;
    }
}
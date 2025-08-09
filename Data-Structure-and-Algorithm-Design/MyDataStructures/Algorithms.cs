using System.Collections;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures;

public class Algorithms
{
    public static char FindFirstUniqueChar(string letter)
    {
        var hashtable = new Dictionary<char, int>();
        foreach (var ch in letter.Where(ch => !hashtable.TryAdd(ch, 1)))
        {
            hashtable[ch] += 1;
        }

        foreach (var ch in letter)
        {
            if(hashtable[ch] == 1)
                return ch;
        }
        throw new Exception("No unique character found");
    }
}
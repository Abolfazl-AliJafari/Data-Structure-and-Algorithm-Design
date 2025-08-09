using System.Text;

namespace Data_Structure_and_Algorithm_Design.MyDataStructures;

public class Reverser
{
    public string ReverseString(string input)
    {
        var output = new StringBuilder();
        Stack<string> stack = new Stack<string>();
        foreach (char ch in input)
        {
            stack.Push(ch.ToString());
        }
        foreach (var item in stack)
        {
            output.Append(item);
        }

        return output.ToString();
    }

    public Queue<T> ReverseQueue<T>(Queue<T> input)
    {
        var output = new Queue<T>();
        var stack = new Stack<T>();
        foreach (var item in input)
        {
            stack.Push(item);
        }

        foreach (var item in stack)
        {
            output.Enqueue(item);
        }
        return output;
    }
}
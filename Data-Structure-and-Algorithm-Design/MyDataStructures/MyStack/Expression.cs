namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyStack;

public class Expression
{
    private readonly List<char> _leftBrackets = ['(', '[', '{', '<'];
    private readonly List<char> _rightBrackets = [')',']','}','>'];

    public bool IsBalance(string expression)
    {
        var stack = new Stack<char>();
        foreach (var ch in expression)
        {
            if (IsLeftBracket(ch))
            {
                stack.Push(ch);
            }
            else if (IsRightBracket(ch))
            {
                if(stack.Count == 0)
                    return false;
                var top = stack.Pop();
                if (!IsBracketsMatch(top, ch))
                {
                    return false;
                }
            }
        }
        return stack.Count == 0;
    }

    private bool IsLeftBracket(char ch)
    {
        return _leftBrackets.Contains(ch);
    }
    private bool IsRightBracket(char ch)
    {
        return _rightBrackets.Contains(ch);
    }

    private bool IsBracketsMatch(char top, char right)
    {
      return _leftBrackets.IndexOf(top) == _rightBrackets.IndexOf(right);   
    }
}
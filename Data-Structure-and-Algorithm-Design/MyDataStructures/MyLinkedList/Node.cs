namespace Data_Structure_and_Algorithm_Design.MyDataStructures.MyLinkedList;

public class Node<T>(T value, Node<T>? next)
{
    public T Value { get; set; } = value;
    public Node<T>? Next { get; set; } = next;
}
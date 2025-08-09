// See https://aka.ms/new-console-template for more information

using Data_Structure_and_Algorithm_Design.MyDataStructures;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyHashTable;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyLinkedList;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyQueue;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyStack;
using Data_Structure_and_Algorithm_Design.MyDataStructures.MyTrees;

var tree = new MyBinarySearchTree();
tree.Insert(10);
tree.Insert(5);
tree.Insert(7);
tree.Insert(12);
Console.WriteLine(tree.ToString('|'));
Console.ReadKey();
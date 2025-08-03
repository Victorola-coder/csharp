using System;
using System.Collections.Generic;

namespace LearningCSharp
{
  class Program
  {
    static void Main(string[] args)
    {
      Console.WriteLine("=== Learning C# Arrays and Collections ===");
      
      // Arrays
      int[] numbers = { 1, 2, 3, 4, 5 };
      string[] names = { "Alice", "Bob", "Charlie" };
      
      Console.WriteLine("Numbers array:");
      for (int i = 0; i < numbers.Length; i++)
      {
        Console.WriteLine($"Index {i}: {numbers[i]}");
      }
      
      Console.WriteLine("\nNames array:");
      foreach (string name in names)
      {
        Console.WriteLine($"Name: {name}");
      }
      
      // Lists (dynamic arrays)
      List<string> fruits = new List<string>();
      fruits.Add("Apple");
      fruits.Add("Banana");
      fruits.Add("Orange");
      
      Console.WriteLine("\nFruits list:");
      foreach (string fruit in fruits)
      {
        Console.WriteLine($"Fruit: {fruit}");
      }
      
      // List with initial values
      List<int> scores = new List<int> { 85, 92, 78, 96, 88 };
      
      
      Console.WriteLine("\nScores:");
      for (int i = 0; i < scores.Count; i++)
      {
        Console.WriteLine($"Score {i + 1}: {scores[i]}");
      }
      
      // Array operations
      Console.WriteLine($"\nNumbers array length: {numbers.Length}");
      Console.WriteLine($"First number: {numbers[0]}");
      Console.WriteLine($"Last number: {numbers[numbers.Length - 1]}");
      
      // List operations
      fruits.Remove("Banana");
      Console.WriteLine($"\nAfter removing Banana, fruits count: {fruits.Count}");
      
      fruits.Insert(1, "Grape");
      Console.WriteLine("After inserting Grape at position 1:");
      foreach (string fruit in fruits)
      {
        Console.WriteLine($"Fruit: {fruit}");
      }
    }
  }
} 
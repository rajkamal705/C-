/*
 => struct:
 -> A struct (short for structure) is a value type in c#.
 -> value types are stored on the stack (not in heap memory like classes).
 -> when you assign a struct to another variable, it copies the value (not reference).
 -> Structs are typically used for small, lightweight objects like points, colors, or coordinates.

 => When to use struct instead of class?
 -> The data structure is small and immutable or has limited mutability.
 -> you don't need inheritance.
 -> you want value-copy semantics(changing one copy doesn't affect other).
*/

// 1: EXAMPLE 
// using System;
// public struct MutablePoint
// {
//     public int X;
//     public int Y;

//     public MutablePoint(int x, int y) => (X, Y) = (x, y);
//     public override string ToString() => $"({X}, {Y})";
// }

// public class Program
// {
//     public static void Main()
//     {
//         var p1 = new MutablePoint(1, 2);
//         // Console.WriteLine(p1);
//         var p2 = p1;
//         p2.Y = 200;
//         Console.WriteLine($"{nameof(p1)} after {nameof(p2)} is modified: {p1}");
//         Console.WriteLine($"{nameof(p2)}: {p2}");

//         MutateAndDisplay(p2);
//         Console.WriteLine($"{nameof(p2)} after passing to a method: {p2}");
//     }

//     private static void MutateAndDisplay(MutablePoint p)
//     {
//         p.X = 100;
//         Console.WriteLine($"Point mutated in a method: {p}");
//     }
// }

// 2: Example
// using System;
// using System.Collections.Generic;

// public struct TaggedInteger
// {
//     public int Number;
//     private List<string> tags;

//     public TaggedInteger(int n)
//     {
//         Number = n;
//         tags = new List<string>();
//     }

//     public void AddTag(string tag) => tags.Add(tag);

//     public override string ToString() => $"{Number} [{string.Join(", ", tags)}]";
// }

// public class Program
// {
//     public static void Main()
//     {
//         var n1 = new TaggedInteger(0);
//         n1.AddTag("A");
//         Console.WriteLine(n1);

//         var n2 = n1;
//         n2.Number = 7;
//         n2.AddTag("B");

//         Console.WriteLine(n1);
//         Console.WriteLine(n2);
//     }
// }


// ENUMERATION TYPES:

/*
 => The System.Enum type and enum constraint:
 -> The System.Enum type is the abstract base class of all enumeration types. 
 -> You can use System.Enum in a base class constraint (that is known as the enum constraint) to specify that a type parameter is an enumeration type.
 -> 
*/

// public enum Season
// {
//     Spring,
//     Autumn,
//     Summer, 
//     Winter
// }

// public class Program
// {
//     public static void Main()
//     {
//         Season a = Season.Autumn;
//         Console.WriteLine($"integral value of {a} is {(int)a}");
//     }
// }

// --------------------------------------------------------------------------
// using System;
// class Program
// {
//     public static void Main()
//     {
//         Console.WriteLine("Enter your name: ");
//         string name = Console.ReadLine();

//         int age = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine($"Hello {name}, you are {age} years old.");

//     }
// }

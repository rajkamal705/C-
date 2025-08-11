/*
 1> ENUM: Enumeration Types.
 -> By default int type, with starting vlaue = 0 and increase by 1 for every element.
*/

// default:
// enum Season
// {
//     Spring,
//     Summer,
//     Autumn,
//     Winter
// }

// type for enum.
// enum ErrorCode : ushort
// {
//     None = 0,
//     Unknown = 1,
//     ConnectionLost = 100,
//     OutlierReading = 200
// }

/*
 => Enumeration types as bit flags:
 -> 
*/

// using System;
// [Flags]
// public enum Days
// {
//     None = 0b_0000_0000,
//     Monday = 0b_0000_0001,
//     Tuesday = 0b_0000_0010,
//     Wednesday = 0b_0000_0100,
//     Thursday = 0b_0000_1000,
//     Friday = 0b_0001_0000,
//     Saturday = 0b_0010_0000,
//     Sunday = 0b_0100_0000,
//     Weekend = Saturday | Sunday

// }

// public class FlagEnumExample
// {
//     public static void Main()
//     {
//         Days meetingDays = Days.Monday | Days.Wednesday | Days.Friday;
//         Console.WriteLine(meetingDays);

//         Days workingFromHomeDays = Days.Thursday | Days.Friday;
//         Console.WriteLine($"join a meeting by phone on: {meetingDays & workingFromHomeDays}");

//         bool isMeetingOnTuesday = (meetingDays & Days.Tuesday) == Days.Tuesday;
//         Console.WriteLine($"Is there a meeting on Tuesday: {isMeetingOnTuesday}");

//         var a = (Days)37;
//         Console.WriteLine(a);

//     }
// }

// Example 2:
// using System;
// public enum Season
// {
//     Spring,
//     Summer,
//     Autumn,
//     Winter
// }

// public class EnumConversionExample
// {
//     public static void Main()
//     {
//         Season a = Season.Autumn;
//         Console.WriteLine(a);
//         Console.WriteLine($"integral part of {a} is {(int)a}");

//         var b = (Season)1;
//         Console.WriteLine(b);

//         var c = (Season)4;
//         Console.WriteLine(c);
//     }
// }

/* 
 => Object and Collection Initializers:
 -> Object Initializers in C# allow you to assign values to properties (or fields) of an object at the time of
    creation, without calling a constructor explicitly for each property.
 -> This is shorthand syntax for creating and initializing objects in one step.
*/

// using System;
// public class Program
// {
//     public static void Main()
//     {
//         Cat cat = new Cat { Age = 10, Name = "Fluffy" };
//         Console.WriteLine(cat.Age + cat.Name);

//         Cat samecat = new Cat("Fluffy") { Age = 20 };
//         Console.WriteLine(samecat.Age + samecat.Name);
//     }
// }

// public class Cat
// {
//     public int Age { get; set; }
//     public string? Name { get; set; }

//     public Cat() { }

//     public Cat(string name)
//     {
//         this.Name = name;
//     }
// }

// Example 2: 
// using System;
// public class Program
// {
//     public static void Main()
//     {
//         var identity = new Matrix
//         {
//             [0, 0] = 1.0,
//             [0, 1] = 0.0,
//             [0, 2] = 0.2,

//             [1, 0] = 0.0,
//             [1, 1] = 1.0,
//             [1, 2] = 0.0,

//             [2, 0] = 0.0,
//             [2, 1] = 0.0,
//             [2, 2] = 1.0,

//         };
//     }
// }

// public class Matrix
// {
//     private double[,] storage = new double[3, 3];

//     // this is not a method — it’s called an indexer in C#.
//     // The return type of the indexer (i.e., matrix[0,1] gives a double)
//     // this Keyword indicating this is an indexer for the current object
//     public double this[int row, int col]
//     {
//         get { return storage[row, col]; }
//         set { storage[row, col] = value; }
//     }
// }

// Example 3:
// using System;
// using System.Collections.Generic;
// public class Program
// {
//     public static void Main()
//     {
//         var thing = new IndexersExample
//         {
//             name = "object one",
//             [1] = '1',
//             [2] = '4',
//             [3] = '9',
//             Size = Math.PI,
//             ['C', 4] = "Middle C"
//         };


//         // alternate way of writing:
//         // var thing = new IndexersExample();
//         // thing.name = "object one";          // public field
//         // thing[1] = '1';                      // indexer: this[int]
//         // thing[2] = '4';                      // indexer: this[int]
//         // thing[3] = '9';                      // indexer: this[int]
//         // thing.Size = Math.PI;               // property setter
//         // thing['C', 4] = "Middle C";         // indexer: this[char, int]

//         this.print();
//     }
// }

// public class IndexersExample
// {
//     public string name;
//     private char[] chars = new char[10];

//     // indexer 
//     public char this[int i]
//     {
//         set { chars[i] = value; }
//     }

//     private Dictionary<(char, int), string> dict = new();

//     // indexer
//     public string this[char c, int i]
//     {
//         set { dict[(c, i)] = value; }
//     }

//     private double _size;
//     public double Size
//     {
//         set { _size = value; }
//     }


//     public void Print()
//     {
//         Console.WriteLine($"Name: {name}");
//         Console.WriteLine($"Size: {_size}");
//         Console.WriteLine("chars:");

//         for (int i = 0; i < chars.Length; i++)
//         {
//             if (chars[i] != '\0')
//             {
//                 Console.WriteLine($"  [{i}] = {chars[i]}");
//             }
//         }

//         Console.WriteLine("dict:");
//         foreach (var kv in dict)
//         {
//             Console.WriteLine($"[{kv.Key.Item1}, {kv.Key.Item2} = {kv.Value}]");
//         }
//     }

// }


// Example 4: Object Initializers with the required modifier
// using System;
// public class Program
// {
//     public static void Main()
//     {
//         var pet = new Pet { Age = 10 };
//     }
// }

// public class Pet
// {
//     // `Age` field is necessary to be initialized.
//     // You don't need to initialize `Name` property
//     public required int Age;
//     public string name;
// }

// Example 5: Object Initializers with the init accessor
// using System;
// public class Program
// {
//     public static void Main()
//     {
//         // The `LastName` property can be set only during initialization. It CAN'T be modified afterwards.
//         // The `FirstName` property can be modified after initialization.
//         var p = new Person { FirstName = "raj", LastName = "kamal" };
//     }
// }

// public class Person
// {
//     public string FirstName { get; set; }
//     public string LastName { get; set; init; }
// }

// Example 6: Object Initializers with class-typed properties
// using System;
// public class Program
// {
//     public static void Main()
//     {
//         var a = new EmbeddedClassTypeA
//         {
//             I = 122,
//             B = false,
//             ClassB = { BI = 100003 }
//         };
//         Console.WriteLine($"After initializing EmbeddedClassTypeA: {a}");

//         var a2 = new EmbeddedClassTypeA
//         {
//             I = 103,
//             B = false,
//             ClassB = new() { BI = 100003 } //New instance
//         };
//         Console.WriteLine($"After initializing EmbeddedClassTypeA a2: {a2}");

//     }
// }


// public class EmbeddedClassTypeA
// {
//     public int I { get; set; }
//     public bool B { get; set; }
//     public string S { get; set; }
//     public EmbeddedClassTypeB ClassB { get; set; }

//     public override string ToString() => $"{I}|{B}|{S}|||{ClassB}";

//     public EmbeddedClassTypeA()
//     {
//         Console.WriteLine($"Entering EmbeddedClassTypeA constructor. Values are: {this}");
//         I = 3;
//         B = true;
//         S = "abc";
//         ClassB = new() { BB = true, BI = 43 };
//         Console.WriteLine($"Exiting EmbeddedClassTypeA constructor. Values are: {this})");
//     }
// }

// public class EmbeddedClassTypeB
// {
//     public int BI { get; set; }
//     public bool BB { get; set; }
//     public string BS { get; set; }

//     public override string ToString() => $"{BI}|{BB}|{BS}";

//     public EmbeddedClassTypeB()
//     {
//         Console.WriteLine($"Entering EmbeddedClassTypeB constructor. Values are: {this}");
//         BI = 23;
//         BB = false;
//         BS = "BBBabc";
//         Console.WriteLine($"Exiting EmbeddedClassTypeB constructor. Values are: {this})");
//     }
// }


/*
=> Collection Initializer:
-> Collection initializers are used to add elements to a collection immediately after it is created.
-> They internally call the collection's Add() method.
-> Can also be used with indexers (e.g., for dictionaries).

Ex: List<int> digits = new List<int>{0, 1, 2, 3, 4, 5, 6};
    List<int> digits2 = new List<int> { 0 + 1, 12 % 3, MakeInt() };

-> You can use collection initializers when: The type implements IEnumerable (like List, Dictionary, HashSet, etc.)
*/

// using System;
// public class Program
// {
//     public static void Main()
//     {
//         List<Cat> cats = new List<Cat>
//         {
//             new Cat {Name="Furry", Age=22},
//             new Cat { Name = "Whiskers", Age = 2 }
//         };

//         List<Cat?> moreCats = new List<Cat?>
//         {
//             new Cat {Name="shivam", Age=5},
//             new Cat { Name = "alokit", Age = 2 },
//             null
//         };

//         List<Cat> allCats = [.. cats, .. moreCats];
//         List<Cat> more = [.. cats, new Cat { Name = "lucy", Age = 1 }, .. moreCats];

//         var dict = new Dictionary<int, string>
//         {
//             [7] = "seven",
//             [13] = "thirteen"
//         };

//         // Another Way: Using .Add(key, value)
//         var dict = new Dictionary<int, string>
//         {
//             {19, "nineteen"},
//             {42, "fortytwo"}
//         };

//     }
// }

// class Cat
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
// }

/*
 => Object intializer with collection readonly property.
*/

// using System;
// public class Program
// {
//     public static void Main()
//     {
//         CatOwner owner = new CatOwner
//         {
//             Cats = {
//                 new Cat { Name = "Sylvester", Age = 8 },
//                 new Cat { Name = "Whiskers", Age = 2 },
//                 new Cat { Name = "Sasha", Age = 14 }
//             }
//         };
//     }
// }

// public class Cat
// {
//     public string Name { get; set; }
//     public int Age { get; set; }
// }

// public class CatOwner
// {
//     public IList<Cat> Cats { get; } = new List<Cat>();
// }
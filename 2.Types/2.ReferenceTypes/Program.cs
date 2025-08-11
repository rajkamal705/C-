// LIST:
// using System;
// using System.Collections.Generic;

// class Program
// {
//     static void Main()
//     {
// List<string> list = new List<string>();
// list.Add("raj kamal");
// list.Add("anshu");
// list.Add("poulami");
// list.Add("koustav");
// list.Add("random");

// foreach (string item in list)
// {
//     Console.WriteLine(item);
// }

// Console.WriteLine(list.Count);
// Console.WriteLine(list.Capacity);

// Dictionary<string, string> dict = new Dictionary<string, string>();
// dict.Add("name", "raj kamal");
// dict.Add("house", "Hilsa");
// dict.Add("email", "r@gmail.com");
// dict.Add("dist", "nalanda");

// printing item:
// foreach (KeyValuePair<string, string> item in dict)
// {
//     Console.WriteLine($"Key: {item.Key}, Value: {item.Value}");
// }

// printing keys:
// Dictionary<string, string>.KeyCollection keyColl = dict.Keys;
// foreach (string item in keyColl) {
//     Console.WriteLine(item);
// }

// printing values:
// Dictionary<string, string>.ValueCollection values = dict.Values;
// foreach (string item in values)
// {
//     Console.WriteLine(item);
// }

//     }
// }

// Arrays:

// using System;
// class Program
// {
//     static void Main()
//     {
//         int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 } };
//         Console.WriteLine(arr[0, 0]);

//         for (int i = 0; i < arr.GetLength(0); i++)
//         {
//             for (int j = 0; j < arr.GetLength(1); j++)
//             {
//                 Console.WriteLine(arr[i, j]);
//             }
//         }
//     }
// }

// LOOP:
// using System;
// class Program
// {
//     static void Main()
//     {
//         // allocate memory in stack not in heap
//         Span<int> storage = stackalloc int[10];
//         int num = 0;
//         foreach (ref int item in storage)
//         {
//             item = num++;
//         }

//         foreach (ref readonly var item in storage)
//         {
//             Console.WriteLine($"{item}");
//         }
//     }
// }


// Loops async:

// using System;
// using System.Collections.Generic;
// using System.Threading.Tasks;
// class Program
// {
//     static async Task Main()
//     {
//         // allocate memory in stack not in heap
//         // Span<int> storage = stackalloc int[10];
//         // int num = 0;
//         // foreach (ref int item in storage)
//         // {
//         //     item = num++;
//         // }

//         // foreach (ref readonly var item in storage)
//         // {
//         //     Console.WriteLine($"{item}");
//         // }

//         await foreach (var item in GenerateSequenceAsync())
//         {
//             Console.WriteLine(item);
//         }
//     }

//     static async IAsyncEnumerable<int> GenerateSequenceAsync()
//     {
//         for (int i = 0; i < 5; i++)
//         {
//             await Task.Delay(1000);
//             yield return i;
//         }
//     }
// }

/*
-> In C#, a namespace is a way to organize your code and avoid name conflicts between classes, interfaces, enums, or other types.

=> Why Use Namespaces?
- To group related code logically
- To avoid naming conflicts
- To make code easier to maintain and understand

*/

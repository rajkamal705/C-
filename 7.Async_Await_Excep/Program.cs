/*
 => Async:
 -> Use the async modifier to specify that a method, lambda expression, or anonymous method is asynchronous.
 -> An async method runs synchronously until it reaches its first await expression, at which point the method is 
    suspended until the awaited task is complete.
 -> Perform time-consuming work without blocking the calling thread (like the UI thread in desktop apps).

*/

// using System;
// using System.Net.Http;
// using System.Threading.Tasks;
// public class Program
// {
//     public static async Task Main()
//     {
//         try
//         {
//             int length = await GetLengthAsync();
//             Console.WriteLine($"Length: {length}");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine($"Error: {ex.Message}");
//         }
//     }

//     public static async Task<int> GetLengthAsync()
//     {
//         HttpClient client = new();
//         string result = await client.GetStringAsync("https://example.com");
//         return result.Length;
//     }
// }

// AWAIT:
// using System;
// using System.Net.Http;
// using System.Threading.Tasks;
// public class Program
// {
//     public static async Task Main()
//     {
//         int bytesLoaded = await DownloadDocsMainPageAsync();
//         Console.WriteLine($"{nameof(Main)}: Downloaded {bytesLoaded} bytes");
//     }

//     private static async Task<int> DownloadDocsMainPageAsync()
//     {
//         Console.WriteLine($"{nameof(DownloadDocsMainPageAsync)}: About to start downloading.");
//         var client = new HttpClient();
//         byte[] content = await client.GetByteArrayAsync("https://learn.microsoft.com/en-us/");

//         Console.WriteLine($"{nameof(DownloadDocsMainPageAsync): Finished Downloading.}");
//         return content.Length;
//     }
// }

// Exception handling:
using System;

public class Program
{
    public static void Main()
    {
        try
        {
            AddProduct(null); // This will trigger the custom exception
        }
        catch (InvalidProductException ex)
        {
            Console.WriteLine($"Custom Exception: {ex.Message}");
        }
    }

    public static void AddProduct(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidProductException("Product name cannot be empty");
        }

        Console.WriteLine("Product added successfully");
    }
}

// Custom exception class
public class InvalidProductException : Exception
{
    public InvalidProductException(string msg) : base(msg) { }
}


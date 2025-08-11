/*
 => Tasks:
 -> I/O-bound code starts an operation represented by a Task or Task<T> object within the async method.
 -> CPU-bound code starts an operation on a background thread with the Task.Run method.

 => Async Programming: 
 -> You can use asynchronous code for both I/O-bound and CPU-bound code, but the implementation is different.
 -> 
*/

// Example 2:
// using System;
// using System.Net.Http;
// using System.Threading.Tasks;
// using System.Text.RegularExpressions;

// namespace DotNetCounterApp
// {
//     class Program
//     {
//         private static readonly HttpClient _httpClient = new HttpClient();

//         static async Task<int> GetDotNetCountAsync(string url)
//         {
//             try
//             {
//                 Console.WriteLine($"Fetching html from : {url}");
//                 string html = await _httpClient.GetStringAsync(url);

//                 int count = Regex.Matches(html, @"\.NET").Count;
//                 return count;
//             }
//             catch (Exception ex)
//             {
//                 Console.WriteLine($"Error occurred: {ex.Message}");
//                 return -1;
//             }
//         }

//         static async Task Main(string[] args)
//         {
//             Console.Write("Enter URL to analyze (e.g., https://dotnetfoundation.org): ");
//             string url = Console.ReadLine();

//             int count = await GetDotNetCountAsync(url);

//             if (count >= 0)
//                 Console.WriteLine($"Number of '.NET' occurrences in the page: {count}");
//             else
//                 Console.WriteLine("Failed to retrieve or process the page.");
//         }
//     }
// }

// Example 3: 
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;

// namespace MultiUserFetcher
// {
//     public class User
//     {
//         public int Id { get; set; }
//         public string Name => $"User{Id}";
//     }

//     class Program
//     {
//         static async Task Main(string[] args)
//         {
//             var userIds = new List<int> { 1, 2, 3, 4, 5 };
//             Console.WriteLine("Fetching users concurrently...");

//             User[] users = await GetUserAsyncByLINQ(userIds);
//             Console.WriteLine("Results:");

//             foreach (var user in users)
//             {
//                 Console.WriteLine($"Id: {user.Id}, Name: {user.name}");
//             }
//         }

//         private static async Task<User> GetUserAsync(int userId)
//         {
//             await Task.Delay(1000); // 1 second delay per user
//             return new User { Id = userId };
//         }

//         private static async Task<User[]> GetUsersAsyncByLINQ(IEnumerable<int> userIds)
//         {
//             // Start all GetUserAsync calls immediately (non-blocking)
//             var getUserTasks = userIds.Select(id => GetUserAsync(id)).ToArray();

//             // Wait until all GetUserAsync tasks complete
//             return await Task.WhenAll(getUserTasks);
//         }
//     }

// }



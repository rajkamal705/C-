/*
=> Sheduling thread: 
-> Thread sheduling is the process where os decide, which thread to run and for how long.
-> non determinstic: you can't predict the exact order of execution.
*/

// using System;
// using System.Threading;
// public class Program
// {
//     public static void Main()
//     {
//         var threadList = new List<Thread>(9);
//         for (int i = 0; i < 9; i++)
//         {
//             var thread = new Thread(() => { new ThreadWithCallback(ShedulingThread.Callback).Process(); });
//             if (i > 3)
//             {
//                 thread.Priority = ThreadPriority.Highest;
//             }
//             else
//             {
//                 thread.Priority = (threadPriority)i;
//             }

//             threadList.add(thread);
//         }

//         threadList.forEach(thread => thread.Start());
//     }

//     public static void Callback(ThreadPriority threadPriority)
//     {
//         Console.WriteLine($"Callback in {threadPriority} priority. \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");
//     }
// }

// public class ThreadWithCallback
// {
//     // Action<T> is an inbuilt delegate in C#. It represents a method that takes one parameter of type T and returns nothing (void).
//     public Action<ThreadPriority> callback;

//     public ThreadWithCallback(Action<ThreadPriority> callback)
//     {
//         this.callback = callback;
//     }

//     public void Process()
//     {
//         Console.WriteLine($"Entered process in {Thread.CurrentThread.Priority} priority.  \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");
//         Thread.Sleep(1000);
//         Console.WriteLine($"Finished process in {Thread.CurrentThread.Priority} priority. \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");

//         if (callback != null)
//         {
//             callback(Thread.CurrentThread.Priority);
//         }
//     }
// }

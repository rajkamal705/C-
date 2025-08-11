/*
 => Threads: 
 -> a thread is a separate path of execution
 -> Every application starts with one thread, called the main thread. But you can create more threads to run tasks concurrently.
 
 => How Threads Work in .NET: 
 -> .NET uses System.Threading.Thread class to manually manage threads.
 -> To start a created thread, call the Thread.Start method
 -> Threads can run independently.
 -> Threads share the same memory space of the application, so they can communicate (but this needs to be synchronized).

 => How To stop thread:
 -> To terminate the execution of a thread, use the System.Threading.CancellationToken. It provides a unified way to stop 
    threads cooperatively.
 -> To terminate the execution of a thread forcibly, in .NET Framework you can use the Thread.Abort method
 -> Thread.Abort method raises a ThreadAbortException on the thread on which it's invoked
 -> If you need to terminate the execution of third-party code forcibly in .NET Core, use the Process.Kill method.
 -> The System.Threading.CancellationToken isn't available before .NET Framework 4. To stop a thread in older .NET 
    Framework versions, use the thread synchronization techniques to implement the cooperative cancellation manually. 

 => Caution: Multi-threading Challenges:
 -> Race Condition: when threads access shared data at the same time.
 -> Deadlocks:  when threads wait for each other forever.
 -> Complex Debugging – hard to track what happened where.

*/

// Example 1: creating a thread.
// using System;
// using System.Threading;
// public class Program
// {
//     public static void Main()
//     {
//         ServerClass serverObj = new ServerClass();
//         Thread InstanceCaller = new(new ThreadStart(serverObj.InstanceMethod));
//         // start the thread
//         InstanceCaller.Start();

//         Console.WriteLine("The Main() thread calls this after " + "starting the new InstanceCaller thread.");

//         Thread staticCaller = new(new ThreadStart(ServerClass.StaticMethod));

//         // start the thread:
//         staticCaller.Start();
//         Console.WriteLine("The Main() thread calls this after " + "starting the new StaticCaller thread.");

//     }
// }

// public class ServerClass
// {
//     public void InstanceMethod()
//     {
//         Console.WriteLine("ServerClass.InstanceMethod is running on another thread.");
//         Thread.Sleep(3000);
//         Console.WriteLine("The instance method called by the worker thread has ended.");
//     }

//     public static void StaticMethod()
//     {
//         Console.WriteLine("ServerClass.StaticMethod is running on another thread.");
//         Thread.Sleep(5000);
//         Console.WriteLine("The static method called by the worker thread has ended.");
//     }
// }

// Example 2: Passing data to thread.
// using System;
// using System.Threading;
// public class Program
// {
//     public static void Main()
//     {
//         ThreadWithState tws = new ThreadWithState("Hii, raj kamal here is creatig this thread", 52);
//         // ThreadStart ts = new ThreadStart(tws.ThreadProc);
//         // Thread t = new Thread(ts);
//         Thread t = new(new ThreadStart(tws.ThreadProc));
//         t.Start();
//         Console.WriteLine("Main thread does some work, then waits.");
//         t.Join();
//         Console.WriteLine("Independent task has completed; main thread ends.");
//     }
// }

// public class ThreadWithState
// {
//     private string _boilerplate;
//     private int _numberValue;

//     public ThreadWithState(string text, int number)
//     {
//         _boilerplate = text;
//         _numberValue = number;
//     }

//     public void ThreadProc()
//     {
//         Console.WriteLine(_boilerplate, _numberValue);
//     }
// }

// Example 3: Retrieving data from threads with callback methods
// using System;
// using System.Threading;
// public class Program
// {
//     public static void Main()
//     {
//         ThreadWithState2 tws = new ThreadWithState2("Hii, raj kamal here using callback method", 52, new ExampleCallback(ResultCallback));
//         Thread t = new(new ThreadStart(tws.ThreadProc));
//         t.Start();
//         Console.WriteLine("Main thread does some work, then waits.");
//         t.Join();
//         Console.WriteLine("Independent task has completed; main thread ends.");
//     }

//     public static void ResultCallback(int lineCount)
//     {
//         Console.WriteLine($"Independent task printed {lineCount} lines.");

//     }
// }

// public class ThreadWithState2
// {
//     private string _boilerplate;
//     private int _numberValue;
//     private ExampleCallback _callback;

//     public ThreadWithState2(string text, int number, ExampleCallback callbackDelegate)
//     {
//         _boilerplate = text;
//         _numberValue = number;
//         _callback = callbackDelegate;
//     }

//     public void ThreadProc()
//     {
//         Console.WriteLine(_boilerplate, _numberValue);
//         _callback?.Invoke(1);
//     }
// }

// Delegate that defines the signature for the callback method.
// public delegate void ExampleCallback(int lineCount);

// rev:
// using System;
// using System.Threading;
// public class Program
// {
//     public static void Main()
//     {
//         ThreadWithState tws = new ThreadWithState("Hii, rajkamal here", 52, new ExampleCallback(ResultCallback));
//         ThreadStart ts = new ThreadStart(tws.ThreadProc);
//         Thread th = new Thread(ts);
//         th.Start();
//         Console.WriteLine("Main thread does some work, then waits.");
//         th.Join();
//         Console.WriteLine(
//               "Independent task has completed; main thread ends.");
//     }

//     public static void ResultCallback(int lineCount)
//     {
//         Console.WriteLine($"Independent task printed {lineCount} lines.");
//     }
// }

// public class ThreadWithState
// {
//     private string _boilerplate;
//     private int _numberValue;
//     ExampleCallback _callback;

//     private ThreadWithState(string text, int num, ExampleCallback callbackMethod)
//     {
//         _boilerplate = text;
//         _numberValue = num;
//         _callback = callbackMethod;
//     }

//     public void ThreadProc()
//     {
//         Console.WriteLine(_boilerplate + _numberValue);
//         _callback?.Invoke(1);
//     }
// }

// referenced method, bec of delegate.
// public delegate void ExampleCallback(int lineCount);


/*
 => Pausing and interrupt thread.
 -> Use Thread.Sleep method.
 -> Thread.CurrentThread is an inbuilt property. It reference to the current executing thread.
 -> Name is public property of thread class, allows you to get or set human readable name.
 -> Timeout.Infinite is a constant defined in the System.Threading.Timeout class. It's value is -1. This specify an infinite timeout duration.

 -> Thread.Interrupt() is a method used to interrupt a thread that is in a waiting, sleeping, or blocked state. When you call
    Interrupt() on a thread, it causes a ThreadInterruptedException to be thrown in that thread, only if it is in a wait or
    sleep state.
*/

// using System;
// using System.Threading;
// public class Example
// {
//    public static void Main()
//    {
//       var sleepingThread = new Thread(Example.SleepIndefinitely);
//       sleepingThread.Name = "Sleeping";
//       sleepingThread.Start();
//       Thread.Sleep(2000);
//       sleepingThread.Interrupt();

//       Thread.Sleep(1000);

//       sleepingThread = new Thread(Example.SleepIndefinitely);
//       sleepingThread.Name = "Sleeping2";
//       sleepingThread.Start();
//       Thread.Sleep(2000);
//       sleepingThread.Abort();
//    }

//    private static void SleepIndefinitely()
//    {
//       Console.WriteLine($"Thread '{Thread.CurrentThread.Name}' about to sleep indefinitely.");

//       try
//       {
//          Thread.Sleep(Timeout.Infinite);
//       }
//       catch (ThreadInterruptedException)
//       {
//          Console.WriteLine($"Thread '{Thread.CurrentThread.Name}' awoken");
//       }
//       catch (ThreadAbortException)
//       {
//          Console.WriteLine($"Thread '{Thread.CurrentThread.Name}' aborted");
//       }
//       finally
//       {
//          Console.WriteLine($"Thread '{Thread.CurrentThread.Name}' executing finally block");
//       }
//       Console.WriteLine($"Thread '{Thread.CurrentThread.Name} finishing normal execution.");
//       Console.WriteLine();
//    }

// }

/*
 => Sheduling Thread:
 -> Thread Scheduling is the process by which the operating system (OS) decides which thread to run and for how long.
 -> Non-deterministic – you cannot predict the exact order or time of execution.
 -> 
*/

namespace snippets;

using System;
using System.Threading;

public class ShedulingThread
{
   public static void Main()
   {
      var threadsList = new List<Thread>(9);
      for (int i = 0; i < 9; i++)
      {
         var thread = new Thread(() => { new ThreadWithCallback(ShedulingThread.Callback).Process(); });
         if (i > 3)
         {
            thread.Priority = ThreadPriority.Highest;
         }
         else
         {
            thread.Priority = (ThreadPriority)i;
         }

         threadsList.Add(thread);
      }

      threadsList.ForEach(thread => thread.Start());

   }

   // use this callback method as delegate: Deligate is a type safe method pointer.
   public static void Callback(ThreadPriority threadPriority)
   {
      Console.WriteLine($"Callback in {threadPriority} priority. \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");
   }

   public class ThreadWithCallback
   {
      // Action<T> is an inbuilt delegate in C#. It represents a method that takes one parameter of type T and returns nothing (void)
      public Action<ThreadPriority> callback;
      public ThreadWithCallback(Action<ThreadPriority> callback)
      {
         this.callback = callback;
      }

      public void Process()
      {
         Console.WriteLine($"Entered process in {Thread.CurrentThread.Priority} priority.  \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");
         Thread.Sleep(1000);
         Console.WriteLine($"Finished process in {Thread.CurrentThread.Priority} priority. \t\t ThreadId: {Thread.CurrentThread.ManagedThreadId}.");

         if (callback != null)
         {
            callback(Thread.CurrentThread.Priority);
         }
      }
   }
}




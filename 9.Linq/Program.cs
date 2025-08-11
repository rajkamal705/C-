/*
 => LINQ: Language Integrated Query.
 -> IEnumerable is an interface in C# defined in System.Collections or System.Collections.Generic namespace. It allows you to 
    iterate through a collection of items using a foreach loop.
 -> IEnumerable: non generic version(non-type-safe collections)
    Ex: using System.Collections;
 -> IEnumerable<T>: Generic Version (strongly type-safe collection)
    Ex: using System.Collectios.Generic;


 Q> When to use IEnumerable:
 1> When you want to return a collection without exposing internal type.
 2> when you are working with Linq queries.
 3> Whey you need readonly forward only iteration.
 
*/

// Example 1:
// List<string> names = new List<string> { "Alice", "Raj", "Kamal" };
// IEnumerable<string> enumerable = names;
// foreach (var name in enumerable)
// {
//     Console.WriteLine(name);
// }

// Example 2: 
// int[] scores = [97, 92, 81, 60];
// IEnumerable<int> scoreQuery =
//    from score in scores
//    where score > 80
//    select score;

// foreach (var i in scoreQuery)
// {
//     Console.WriteLine(i + " ");
// }

// Example 3: 
// int[] numbers = [0, 1, 2, 3, 4, 5, 6];
// var numQuery = from num in numbers
//                where (num % 2 == 0)
//                select num;
// foreach (int num in numQuery)
// {
//     Console.WriteLine(num);
// }

/*
 => IQueryable:
 -> IQueryable<T> is an interface in c#, that extends IEnumerable<T> and is designed for querying data from remote sources
    (like database using Entity Frameword or LINQ to SQL).
 Ex: using System.Linq;
     public interface IQueryable<out T>: IEnumerable<T>

 => Diff between IEnumerable and IQueryable

    IEnumerable<T>                                               IQueryable<T>
    ----------------                                            -----------------
    -> In memory(client side)                               -> on data source (server side)
    -> Best for in memory collection                        -> Remote Queries (database)
       (List, Array)
    -> Query executes when iterated                         -> Query executes when enumerated.
    -> Query not translated to sql                          -> Translate C# expression in to sql
                                                                                                               
*/

// Example 4:
// Northwnd db = new Northwnd(@"c:\northwnd.mdf");
// // Query for customers in london.
// IQueryable<Customer> custQuery = from cust in db.customers
//                                  where cust.City == "London"
//                                  select cust;

// Example 5:
// int[] scores = [1, 10, 4, 5, 8, 20, 30, 56, 80];
// IEnumerable<int> highScoresQuery = (from score in scores
//                                    where score > 10
//                                    orderby score descending
//                                    select score).Count();

// IEnumerable<string> highScoresQuery2 = from score in scores
//                                        where score > 10
//                                        orderby score ascending
//                                        select score;

// foreach (var val in highScoresQuery)
// {
//     Console.WriteLine(val);
// }

// var totalCount = from score in scores
//                  where score > 10
//                  orderby score ascending
//                  select score;
// Console.WriteLine(totalCount);

// Example 6: 




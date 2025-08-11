/*
 => STRUCT:
 -> A struct in C# is a value type, while a class is a reference type.
 -> Stores data directly (on the stack in most cases)
 -> Copied by value (not by reference)
 -> Cannot be inherited from (but can implement interfaces)
 -> Lightweight and best for small data containers
*/

// using System;
// public class Program
// {
//     static void Main()
//     {
//         var p1 = new Coords(0, 0);
//         Console.WriteLine(p1);  // output: (0, 0)

//         var p2 = p1 with { X = 3 };
//         Console.WriteLine(p2);

//         var p3 = p1 with { X = 1, Y = 4 };
//         Console.WriteLine(p3);

//     }
// }

// struct Coords
// {
//     // using get; we make it unmutable
//     public double X { get; }
//     public double Y { get; }

//     public Coords(double x, double y)
//     {
//         X = x;
//         Y = y;
//     }

//     public override string ToString() => $"({X}, {Y})";
// }

/*
 READ ONLY STRUCT: 
 -> You use the readonly modifier to declare that a structure type is immutable. 
 -> All data members of a readonly struct must be read-only as follows:
    1> Any field declaration must have the readonly modifier.
    2> Any property, including automatically implemented ones, must be read-only or init only. 
 -> That guarantees that no member of a readonly struct modifies the state of the struct. That means 
    that other instance members except constructors are implicitly readonly.
 -> X and Y are get; init; → set only in constructor or during initialization.

*/

// public readonly struct Coords
// {
//     public Coords(double x, double y)
//     {
//         X = x;
//         Y = y;
//     }

//     public double X { get; init; }
//     public double Y { get; init; }

//     public readonly double Sum()
//     {
//         return X + Y;
//     }

//     public override string ToString() => $"({X}, {Y})";
// }

/*
 => Read only instance member:
 -> a readonly member can call a non-readonly member. In that case, the compiler creates a copy
    of the structure instance and calls the non-readonly member on that copy. As a result, the original structure 
    instance isn't modified.

 1>  You can also apply the readonly modifier to methods that override methods declared in System object
 -> public readonly double Sum() {
      return X + Y;
    }

 2> public readonly override string ToString() => $"({X}, {Y})";
 3> You can apply the readonly modifier to a property or indexer with an init accessor:
    Ex: public readonly double X { get; init; }
    
*/


/*
 => Nondestructive mutation:
 -> You can use the with expression to produce a copy of a structure-type instance with the specified properties
    and fields modified.
 -> You use object initializer syntax to specify what members to modify and their new values,
*/

// readonly struct Coords
// {
//     public Coords(double x, double y)
//     {
//         X = x;
//         Y = y;
//     }
//     public double X { get; init; }
//     public double Y { get; init; }

//     public override string ToString() => $"({X}, {Y})";

// }

// public, private, protected, internal:
// protected:

// using System;
// public class ChildPoint : Point
// {
//     static void Main()
//     {
//         var point = new ChildPoint();
//         point.x = 10;
//         point.y = 20;
//         Console.WriteLine($"x: {point.x} and y: {point.y}");
//     }
// }

// public class Point
// {
//     protected int x;
//     protected int y;
// }

/*
 => RECORDS:
 -> A record in C# is a class or struct that provides special syntax and behavior for working with data models.
 
## When to use records
1> You want value equality instead of reference equality: value equality means that two variables of a record
   type are equal if the types match and all property and field values compare equal.
2> You prefer immutability: An immutable type is one that prevents you from changing any property or field values 
   of an object after it's instantiated. 

*/

// using System;
// public static class Program
// {
//     public static void Main()
//     {
//         Person p = new("Raj", "kamal");
//         Console.WriteLine(p);
//     }
// }

// public record Person(string fName, string lName);

// value equality:
// using System;
// public static class Program
// {
//     public static void Main()
//     {
//         var phoneNum = new string[2];
//         Person p1 = new("raj", "kamal", phoneNum);
//         Person p2 = new("raj", "kamal", phoneNum);
//         Console.WriteLine(p1 == p2);
//         p1.PhoneNum[0] = "555-1234";
//         Console.WriteLine(p1 == p2); // output: True

//         Console.WriteLine(ReferenceEquals(p1, p2)); // output: False
//     }
// }

// public record Person(string FName, string LName, string[] PhoneNum);


/*
=> Primary Constructor:
-> You can add parameters to a struct or class declaration to create a primary constructor. 
-> A primary constructor allows you to define constructor parameters inside the class/struct header and use them
   throughout the class body.
-> Behind the scene, Primary constructor donot automatically generate fields or properties.They just make the parameters
   available in the class body.

=> Several rules clarify that these constructors are parameters:
1> Primary constructor parameters might not be stored if they aren't needed.
2> Primary constructor parameters aren't members of the class. For example, a primary constructor parameter named param can't be accessed as this.param.
3> Primary constructor parameters can be assigned to.
4> Primary constructor parameters don't become properties, except in record types.

*/

/*
1> Primary constructor parameters might not be stored if they aren't needed: 
-> Here, message is not used anywhere in the class body.
-> The compiler can safely ignore or optimize out the message parameter — no memory is allocated to store it.
*/

// ex: 
// public class Logger(string message)
// {
//     public void Log()
//     {
//         Console.WriteLine("Logging something...");
//     }
// }

/*
 2> Primary constructor parameters aren't members of the class
 -> You can access name directly within the class, but not through this.name.
 -> Because name is not a member, it doesn't live as a part of the class instance like a field or property.
*/

// public class Person(string name)
// {
//     public void SayHello()
//     {
//         // Console.WriteLine(this.name); //Error
//         Console.WriteLine(name);        //directly accessible
//     }
// }

/*
 3> Primary constructor parameters can be assigned to.
 -> The parameter name is used to initialize a property called Name.
 */
// public class Product(string name)
// {
//    public string Name { get; } = name;
// }

/* 
 4> Primary constructor parameters don't become properties, except in record types
 -> Records automatically promote constructor parameters to public properties.

*/

// using System;
// public static class Program
// {
//    static void Main()
//    {
//       var car = new Car("Bmw");
//       Console.WriteLine(car.Brand);
//    }
// }
// public record Car(string Brand);

/*
-> The following code initializes two readonly (immutable) properties that are computed from primary constructor
   parameters:
*/

// public readonly struct Distance(double dx, double dy)
// {
//    public readonly double Magnitude { get; } = Math.sqrt(dx * dx + dy * dy);
//    public readonly double Direction { get; } = Math.Atan2(dy, dx);
// }


/*
=> Create mutable state
-> You can also use primary constructors for properties that aren't readonly.
*/

// public readonly struct Distance(double dx, double dy)
// {
//    public readonly double Magnitude { get; } = Math.sqrt(dx * dx + dy * dy);
//    public readonly double Direction { get; } = Math.Atan2(dy, dx);

//    public void Translate(double deltaX, double deltaY)
//    {
//       dx += deltaX;
//       dy += deltaY;
//    }

//    public Distance() : this(0, 0) { }
// }


/*
 => INTERFACE:
*/

// using System;
// public interface IShape
// {
//    double Area();
//    string Name { get; }
// }

// public class Circle : IShape
// {
//    public double Radius { get; set; }

//    public Circle(double radius)
//    {
//       Radius = radius;
//    }

//    public double Area() => Math.PI * Radius * Radius;

//    public string Name => "Circle";
//    // public string Name
//    // {
//    //    get { return "Circle"; }
//    // }
// }

// public class Program
// {
//    public static void Main()
//    {
//       Circle c = new Circle(5.0);
//       IShape shape = c;

//       Console.WriteLine($"Shape: {shape.Name}");
//       Console.WriteLine($"Radius: {c.Radius}");
//       Console.WriteLine($"Area: {shape.Area():F2}");
//    }
// }


// Example 2:
// using System;
// interface IEquatable<T>
// {
//    bool Equals(T obj);
// }

// public class Car : IEquatable<Car>
// {
//    // Car has 3 properties: Make, Model, and Year — all nullable strings (string?).
//    // string? means they can be null (nullability supported from C# 8+).
//    public string? Make { get; set; }
//    public string? Model { get; set; }
//    public string? Year { get; set; }

//    public bool Equals(Car? car)
//    {
//       return (this.Make, this.Model, this.Year) == (car?.Make, car?.Model, car?.Year);
//    }
// }

// public class Program
// {
//    public static void Main()
//    {
//       // Create Car objects
//       Car car1 = new Car { Make = "Toyota", Model = "Camry", Year = "2020" };
//       Car car2 = new Car { Make = "Toyota", Model = "Camry", Year = "2020" };
//       Car car3 = new Car { Make = "Honda", Model = "Civic", Year = "2020" };
//       Car car4 = new Car { Make = "Toyota", Model = "Camry", Year = "2021" };
//       Car? carNull = null;

//       Console.WriteLine("car1 == car2: " + car1.Equals(car2)); // true
//       Console.WriteLine("car1 == car3: " + car1.Equals(car3)); // false
//       Console.WriteLine("car1 == car4: " + car1.Equals(car4)); // false
//       Console.WriteLine("car1 == null: " + car1.Equals(carNull)); // false
//       Console.WriteLine("car1 == car1: " + car1.Equals(car1)); // true
//    }
// }


/*
 => Abstract:
 -> The abstract modifier indicates that the thing being modified has a missing or incomplete implementation.
 ->  Members marked as abstract must be implemented by non-abstract classes that derive from the abstract class.
*/

// example 1: 
// using System;
// abstract class Shape
// {
//    public abstract int GetArea();
// }

// class Square : Shape
// {
//    private int _side;

//    public Square(int n) => _side = n;

//    public override int GetArea() => _side * _side;
// }

// public class Program
// {
//    public static void Main()
//    {
//       var sq = new Square(5);
//       Console.WriteLine($"Area of the square = {sq.GetArea()}");

//    }
// }

// example 2:
// using System;
// abstract class BaseClass
// {
//    protected int _x = 100;
//    protected int _y = 150;

//    public abstract void AbstractMethod();

//    //abstract properties:
//    public abstract int X { get; }
//    public abstract int Y { get; }
// }

// class DerivedClass : BaseClass
// {
//    public override void AbstractMethod()
//    {
//       _x++;
//       _y++;
//    }

//    public override int X
//    {
//       get
//       {
//          return _x + 10;
//       }
//    }

//    public override int Y
//    {
//       get
//       {
//          return _y + 10;
//       }
//    }
// }

// public class Program
// {
//    public static void Main()
//    {
//       var obj = new DerivedClass();
//       obj.AbstractMethod();
//       Console.WriteLine($"x = {obj.X}, y = {obj.Y}");

//       BaseClass bc = new BaseClass();   // you can't instantiate the abstract class. 
//    }
// }

// Example 3: 

using System;
public abstract class Shape
{
   public string Color { get; set; }

   protected Shape(string color)
   {
      Color = color;
      Console.WriteLine($"Created a shape with color {color}.");
   }

   public abstract double CalculateArea();

}

public class Square : Shape
{
   public double _side { get; set; }

   public Square(string color, double side) : base(color)
   {
      _side = side;
   }

   public override double CalculateArea()
   {
      return _side * _side;
   }
}

public class Program
{
   public static void Main()
   {
      Square sq = new Square("red", 5);
      Console.WriteLine($"Area of the square: {sq.CalculateArea()}");

   }
}


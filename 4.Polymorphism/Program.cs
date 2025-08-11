/*
 => POLYMORPHISM:
 -> Polymorphism allows an object to teke many forms, meaning a single entity can behave differently in diff scenarios.
 -> This is achieved through method overloading and overriding, allowing objects to be treated as instances of 
    their base class. 

 => Key aspects of Polymorphism in C#: 
 1> Method Overloading: Multiple methods with the same name but different parameters or return types can coexist
    within a class. 

 2> Method overriding: When a derived class defines a method with the same name and signature as a method in its base class.

 3> Base Class References: You can use a base class reference to call methods on objects of derived classes.

 => Benefits of polymorphism:
 -> Flexibility:
    Polymorphism allows you to write code that can work with different types of objects, making your code more 
    adaptable to changing requirements. 
 -> Reusability:
    By using shared interfaces or base classes, you can reuse code and avoid redundancy. 
 
*/

/*
 => Virtual Polymorphism:
 -> The virtual keyword is used to modify a method, property, indexer, or event declaration and allow for it 
    to be overridden in a derived class. 
 -> By default, methods are non-virtual. You cannot override a non-virtual method.


*/

// Example: 1
// using System;
// public class Animal
// {
//     public virtual void Speak()
//     {
//         Console.WriteLine("Animal speaks.");
//     }
// }

// public class Dog : Animal
// {
//     public override void Speak()
//     {
//         Console.WriteLine("Dog barks.");
//     }
// }

// public class Cat : Animal
// {
//     public override void Speak()
//     {
//         Console.WriteLine("Cat meows.");
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         Animal animal1 = new Dog();
//         Animal animal2 = new Cat();

//         animal1.Speak();  // Dog barks.
//         animal2.Speak();  // Cat meows.
//     }
// }

// Example 2: 
// using System;
// public class Shape
// {
//     public int X { get; private set; }
//     public int Y { get; private set; }
//     public int Height { get; set; }
//     public int Width { get; set; }

//     public virtual void Draw()
//     {
//         Console.WriteLine("Performing base class drawing tasks");
//     }
// }

// public class Circle : Shape
// {
//     public override void Draw()
//     {
//         Console.WriteLine("Drawing a rectangle");
//         base.Draw();
//     }
// }

// public class Rectangle : Shape
// {
//     public override void Draw()
//     {
//         // Code to draw a rectangle...
//         Console.WriteLine("Drawing a rectangle");
//         base.Draw();
//     }
// }

// public class Triangle : Shape
// {
//     public override void Draw()
//     {
//         // Code to draw a triangle...
//         Console.WriteLine("Drawing a triangle");
//         base.Draw();
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         var shapes = new List<Shape>
//         {
//             new Rectangle(),
//             new Circle(),
//             new Triangle()
//         };

//         foreach (var shape in shapes)
//         {
//             shape.Draw();
//         }
//     }
// }

// Example: 3
// using System;
// public class BaseClass
// {
//     public virtual void DoWork() { }

//     public virtual int WorkProperty
//     {
//         get { return 0; }
//     }
// }

// public class DerivedClass : BaseClass
// {
//     public override void DoWork() { }
//     public override int WorkProperty
//     {
//         get { return 0; }
//     }
// }

// public class Program {
//     public static void Main()
//     {
//         DerivedClass B = new DerivedClass();
//         B.DoWork();

//         BaseClass A = B;
//         A.DoWork();
//     }
// }

// Example 4:
// If you want your derived class to have a member with the same name as a member in a base class, 
// you can use the new keyword to hide the base class member.

// using System;
// public class BaseClass
// {
//     public int WorkField;
//     public virtual void DoWork() { WorkField++; }

//     public virtual int WorkProperty
//     {
//         get { return 0; }
//     }
// }

// public class DerivedClass : BaseClass
// {
//     public new int WorkField;
//     public new void DoWork() { WorkField++; }
//     public override int WorkProperty
//     {
//         get { return 0; }
//     }
// }

// public class Program
// {
//     public static void Main()
//     {
//         DerivedClass B = new DerivedClass();
//         B.DoWork();

//         BaseClass A = (BaseClass)B;
//         A.DoWork();
//     }
// }

/*
 -> Use override when you want polymorphism and behavior replacement.
 -> Use new carefully when you want to define a completely separate member, but it can be confusing.
 -> Avoid naming hidden members the same as base members unless absolutely necessary.
*/

/*
 => Prevent derived classes from overriding virtual members: 
 -> Virtual members remain virtual, regardless of how many classes have been declared between the virtual member 
    and the class that originally declared it. If class A declares a virtual member, and class B derives from A,
    and class C derives from B, class C inherits the virtual member, and may override it, regardless of whether class
    B declared an override for that member.
 -> A derived class can stop virtual inheritance by declaring an override as sealed. Stopping inheritance requires 
    putting the sealed keyword before the override keyword in the class member declaration.
*/

public class A
{
    public virtual void DoWork() { }
}
public class B : A
{
    public override void DoWork() { }
}

public class C : B
{
    public sealed override void DoWork() { }
}

// Sealed methods can be replaced by derived classes by using the new keyword
public class D : C
{
    public new void DoWork() { }
}
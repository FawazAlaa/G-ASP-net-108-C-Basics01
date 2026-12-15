#region Question 1

// What is a generic class? Why use generics?
//a generic class is a class that can work with any data type. It allows you to define a class with a placeholder for the data type,
//which can be specified when creating an instance of the class.  why use generices because this provides flexibility and reusability in your code,
//as you can create instances of the generic class with different data types without having to write separate classes for each type.
#endregion
#region Question2 
//Write a generic class Container<T> with Add and Get
//methods.
using System.Data;
using System.Numerics;
using System.Reflection.Metadata;
using System.Xml.Serialization;

//public class Container<T>
//{
//    private List<T> items = new List<T>();
//    public void Add(T item)
//    {
//        items.Add(item);
//    }
//    public T Get(int index)
//    {
//        if (index < 0 || index >= items.Count)
//        {
//            throw new ArgumentOutOfRangeException("Index is out of range.");
//        }
//        return items[index];
//    }
//}
#endregion
#region Question 3
//:What are multiple type parameters? Write Pair<TKey,
//TValue >.
//multiple type parameters allow you to define a generic class or method that can work with more than one data type.
void Pair<TKey, TValue>(TKey key, TValue value)
{
    Console.WriteLine($"Key: {key}, Value: {value}");
}
#endregion
#region Question 4
//What is a generic method? Write Swap<T> method.
//a generic method is a method or a function that can work with different data types.
//It allows you to define a method with a placeholder for the data type, which can be specified when calling the method.
//void Swap<T>(ref T a,ref T b)
//{
//    T temp = a;
//    a = b;
//    b = temp;
//}

#endregion
#region Question 5
// Write a generic method FindMax < T > that finds maximum value
//T FindMax<T>(T a, T b) where T : IComparable<T>
//{
//    return a.CompareTo(b) > 0 ? a : b;
//}
#endregion
#region Question 6
//What is a generic interface? Write IRepository<T>.
//generic interface is an interface that can work with different data types. It allows you to define an interface with a placeholder for the data type,
//which can be specified when implementing the interface.
//public interface IRepository<T>
//{
//    void Add(T item);
//    T Get(int index);
//}
#endregion

#region Question 7
// What is the 'struct' constraint? Write an example.
//a struct constraint is a constraint that can be applied to a generic type parameter to specify that the type must be a value type (struct).
//the struct constraint specifies that T must be a non-nullable value type, not necessarily a user-defined struct.
void PrintValue<T>(T value) where T : struct
{
    Console.WriteLine(value);
}
PrintValue(5.5);      // Valid - double
PrintValue(true);     // Valid - bool
                      //PrintValue("Hello");  // Invalid - string is a reference type

#endregion
#region Question 8
//What is the 'class' constraint? Write an example.
//a class constraint is a constraint that can be applied to a generic type parameter to specify that the type must be a reference type (class).
//the class constraint specifies that T must be a reference type, which includes classes, interfaces, delegates, string and arrays.
//void PrintReference<T>(T value) where T : class
//{
//    Console.WriteLine(value);
//}
////PrintReference(5.5);      // Invalid - double is a value type
////PrintReference(true);     // Invalid - bool is a value type
//PrintReference("Hello");  // Valid - string is a reference type

#endregion


#region Question 9
// What is the 'new()' constraint? Write an example.
//the new() constraint is a constraint that can be applied to a generic type parameter to specify that the type must have a public parameterless constructor.
//must have a public parameterless constructor, which allows you to create instances of the type using the new operator without any arguments.
//void CreateInstance<T>() where T : new()
//{
//    T instance = new T();
//    Console.WriteLine($"Created instance of type: {typeof(T).Name}");
//}
//CreateInstance<MyClass>();  // Valid - MyClass has a public parameterless constructor
//public class MyClass
//{
//    public MyClass()
//    {
//        // Parameterless constructor
//    }
//}
#endregion

#region Question 10
// What is the interface constraint? Write an example.
//the interface constraint is a constraint that can be applied to a generic type parameter to specify that the type must implement a specific interface.
//T FindMax<T>(T a, T b) where T : IComparable<T>
//{
//    return a.CompareTo(b) > 0 ? a : b;
//}


#endregion
#region Question 11
// What is the base class constraint? Write an example.
//the base class constraint is a constraint that can be applied to a generic type parameter to specify that the type must inherit from a specific base class.
//T must be the specified base class itself or a class that inherits from it.
//void PrintDetails<T>(T shipment) where T : Shipment
//{
//    Console.WriteLine(shipment.TrackingCode);
//    Console.WriteLine(shipment.Weight);
//}
#endregion
#region Question 12
//How do you apply multiple constraints? Write an example.
//You can apply multiple constraints to a generic type parameter by separating them with commas in the where clause.
//void ProcessShipment<T>(T shipment) where T : Shipment, IComparable<T>
//{
//    Console.WriteLine(shipment.TrackingCode);
//    Console.WriteLine(shipment.Weight);
//}

//public class Shipment
//{
//    public string TrackingCode { get; set; }
//    public double Weight { get; set; }
//}


#endregion
#region Question 13
// What does the 'default' keyword do in generics?
//the default keyword in generics is used to obtain the default value of a generic type parameter.

#endregion
#region Question 14
//Write a SafeList<T> that returns default when the index is invalid.
//public class SafeList<T>
//{
//    private List<T> items = new List<T>();
//    public void Add(T item)
//    {
//        items.Add(item);
//    }
//    public T Get(int index)
//    {
//        if (index < 0 || index >= items.Count)
//        {
//            return default(T); // Return default value for the type T
//        }
//        return items[index];
//    }
//}

#endregion
#region Question 15
//What is covariance? Explain the 'out' keyword.
//Covariance is a concept in generics that allows you to use a more derived type than originally specified.
//It enables you to assign an object of a more derived type to a variable of a less derived type.
//The out keyword specifies that the generic type parameter T is intended to be used as an output type rather than a direct input parameter.
//However, not every method has to return T.
#endregion
#region Question 16
//What is contravariance? Explain the 'in' keyword.
//Contravariance is the opposite of covariance.
//It allows a generic interface or delegate with a base reference type to be assigned to one with a derived reference type.
//The in keyword specifies that the generic type parameter can be used as a direct input parameter, but not directly as a return type.
#endregion
#region Question 17
//What is the difference between covariance and contravariance ?
//Covariance allows you to assign a derived to a base type, while contravariance allows you to assign a base to a derived type.
//meaning that covariance is used for output scenarios, while contravariance is used for input scenarios.
#endregion
#region Question 18
//Q18: How do static members work in generic types?

//// Static members in generic types belong to the constructed
// generic type rather than individual instances.
// Each distinct constructed generic type has its own copy
// of static fields. Static members may use the generic type
// parameter T, but they are not required to.
#endregion
#region Question 19
//How can you inherit from a generic class?
//You inherit from a generic class just as you would from a normal class, but you must specify its generic type argument.
//The derived class can be generic or non-generic.
#endregion
#region Question 20
// Complete Exercise -Create a generic Cache < TKey,
//TValue>with Add, Get, Remove, Contains, and expiration support.

public class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, (TValue Value, DateTime? Expiration)>
        items = new();

    public void Add(TKey key, TValue value, TimeSpan? duration = null)
    {
        DateTime? expiration = duration.HasValue
            ? DateTime.UtcNow.Add(duration.Value)
            : null;

        items[key] = (value, expiration);
    }

    public TValue? Get(TKey key)
    {
        if (Contains(key))
        {
            return items[key].Value;
        }

        return default;
    }

    public void Remove(TKey key)
    {
        items.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!items.TryGetValue(key, out var item))
        {
            return false;
        }

        if (item.Expiration.HasValue &&
            DateTime.UtcNow >= item.Expiration.Value)
        {
            items.Remove(key);
            return false;
        }

        return true;
    }
}

#endregion



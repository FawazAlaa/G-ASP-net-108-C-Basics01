#region Question 1

// What is a generic class? Why use generics?
//a generic class is a class that can work with any data type. It allows you to define a class with a placeholder for the data type,
//which can be specified when creating an instance of the class.  why use generices because this provides flexibility and reusability in your code,
//as you can create instances of the generic class with different data types without having to write separate classes for each type.
#endregion
#region Question2 
//Write a generic class Container<T> with Add and Get
//methods.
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


#endregion


#region Question 8


#endregion


#region Question 9

#endregion

#region Question 10

#endregion
#region Question 11

#endregion
#region Question 12

#endregion
#region Question 13

#endregion
#region Question 14

#endregion
#region Question 15

#endregion
#region Question 16

#endregion
#region Question 17

#endregion
#region Question 18

#endregion
#region Question 19

#endregion
#region Question 20

#endregion



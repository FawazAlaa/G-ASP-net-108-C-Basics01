#region Question 1
//Overloading, Overriding, and Binding
//a) What is Abstraction in Object-Oriented Programming?
//abstraction is a fundamental concept in object-oriented programming that focuses on exposing only the essential features of an object while hiding the unnecessary details.
//It allows developers to create simplified models of complex systems, enabling them to work with high-level concepts without needing to understand the underlying implementation details.
//Abstraction can be achieved through abstract classes and interfaces, which define a contract for derived classes to
//implement specific behaviors while keeping the implementation hidden.
//b) Why is abstraction considered one of the four pillars of OOP?
//Abstraction is considered one of the four pillars of OOP because it allows developers to focus on the essential features of an object while hiding the complex implementation details.
//This leads to better code organization, maintainability, and reusability.
//Q2 Abstract Classes vs. Interfaces
//a) What is the difference between an Abstract Class and an Interface?
//Abstract Class: An abstract class is a class that cannot be instantiated on its own and may contain both abstract methods (without implementation) 
//and concrete methods (with implementation). It serves as a base class for other classes to inherit from and provides a common structure and behavior for its derived classes.
//Interface: An interface is a contract that defines a set of methods and properties that a class must implement.you can think of an interface as a blueprint for a class, specifying what methods and properties it should have,
//but not providing any implementation details.you can assign multiple interfaces to a class, allowing for more flexible and modular design.
//b) When would you choose an Interface instead of an Abstract Class?
//You would choose an Interface when you want to define a contract that can be implemented by classes that are not related through inheritance.
//Interfaces are useful for achieving multiple inheritance-like behavior, where a class can implement multiple interfaces.
//They are also useful when you want to ensure that certain methods and properties are available across different classes,
//regardless of their inheritance hierarchy. you ask this question class is a relation and interface is able to relation
//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
//No, a class cannot inherit from multiple abstract classes in C#. C# supports single inheritance for classes, meaning a class can only inherit from one base class (abstract or concrete).
//However, a class can implement multiple interfaces, allowing it to inherit behavior from multiple sources. This provides a way to achieve polymorphism and code reuse without the limitations of single inheritance.


#endregion
#region Question2 
//a) What is the purpose of the sealed keyword when applied to a class?
//The sealed keyword, when applied to a class, prevents any other class from inheriting from it,
//effectively stopping the inheritance chain at that point.
//b) What is the difference between a sealed class and a sealed method?
////Sealed class: A sealed class cannot be inherited by any other class. It is the final class in the inheritance hierarchy.
//Sealed method: A sealed method is a method that cannot be overridden in any derived class.
//c) Can a sealed method be overridden? Why?
//No, a sealed method cannot be overridden. The purpose of sealing a method is to prevent further overriding in derived classes,
//ensuring that the implementation remains unchanged in the inheritance hierarchy.



#endregion
#region Question 3
using Main;


using Main;


Driver driver = new Driver()
{
    DriverId = 1,
    FullName = "Ahmed Mohamed",
    PhoneNumber = "01234567890"
};

DeliveryCenter deliveryCenter = new DeliveryCenter();
deliveryCenter.Name = "Delivery Center";
deliveryCenter.Driver = driver;

StandardShipment standardShipment = new StandardShipment(
    "Fawaz1",
    "Laptop",
    3m,
    80m,
    new DeliveryAddress("Alexandria", "Street", 1)
);
ExpressShipment expressShipment = new ExpressShipment(
    "Fawaz2",
    "Mobile Phone",
    2m,
    60m,
    new DeliveryAddress("Cairo", "Street", 2),
    30m
);
InternationalShipment internationalShipment = new InternationalShipment(
    "Fawaz3",
    "Television",
    8m,
    120m,
    new DeliveryAddress("Berlin", "Street", 3),
    100m,
    "Germany"
);

deliveryCenter.AddShipment(standardShipment);
deliveryCenter.AddShipment(expressShipment);
deliveryCenter.AddShipment(internationalShipment);


Console.WriteLine("=============");
Console.WriteLine(deliveryCenter.Name);
Console.WriteLine("=====");
Console.WriteLine($"Driver: {driver.FullName}");
Console.WriteLine("------------");

deliveryCenter.PrintAllShipments();

Console.WriteLine("======");
Console.WriteLine("Printing");

DeliveryHelper.PrintShipmentDetails(standardShipment);
DeliveryHelper.PrintShipmentDetails(expressShipment);
DeliveryHelper.PrintShipmentDetails(internationalShipment);


Console.WriteLine("=========");
Console.WriteLine("Updating Weight");

Console.WriteLine($"Original Weight: {standardShipment.Weight} KG");

standardShipment.UpdateWeight(5m);

Console.WriteLine($"Updated Weight: {standardShipment.Weight} KG");

standardShipment.UpdateWeight(5m, 0.5m);

Console.WriteLine($"Updated Weight After Packing: {standardShipment.Weight} KG");


Console.WriteLine("=============");
Console.WriteLine("Printing");

Shipment[] shipments =
{
    standardShipment,
    expressShipment,
    internationalShipment
};

foreach (Shipment shipment in shipments)
{
    shipment.PrintShipment();
}


CompletedShipment completedShipment = new CompletedShipment(
    "Fawaz1",
    "laptops",
    2m,
    50m,
    new DeliveryAddress("Alexandria", " Street", 4)
);


PriorityInternationalShipment priorityShipment =
    new PriorityInternationalShipment(
        "Fawaz2",
        "star",
        5m,
        100m,
        new DeliveryAddress("deutchland", " Street", 5),
        80m,
        "Germany"
    );

priorityShipment.GenerateCustomsReport();

// GenerateCustomsReport() is a sealed override.
// Classes inheriting from PriorityInternationalShipment
// cannot override this method again.

#endregion
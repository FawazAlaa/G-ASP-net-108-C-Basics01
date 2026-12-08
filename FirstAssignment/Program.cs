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
    "SH001",
    "Laptop",
    3m,
    80m,
    new DeliveryAddress("Alexandria", "Main Street", 10)
);

ExpressShipment expressShipment = new ExpressShipment(
    "SH002",
    "Mobile Phone",
    2m,
    60m,
    new DeliveryAddress("Cairo", "Main Street", 20),
    30m
);

InternationalShipment internationalShipment =
    new InternationalShipment(
        "SH003",
        "Television",
        8m,
        120m,
        new DeliveryAddress("Berlin", "Main Street", 30),
        100m,
        "Germany"
    );

deliveryCenter.AddShipment(standardShipment);
deliveryCenter.AddShipment(expressShipment);
deliveryCenter.AddShipment(internationalShipment);

Console.WriteLine("==========================================");
Console.WriteLine(deliveryCenter.Name);
Console.WriteLine("==========================================");

deliveryCenter.PrintAllShipments();


Console.WriteLine("==========================================");
Console.WriteLine("Tracking Status");
Console.WriteLine("==========================================");

deliveryCenter.PrintTrackingStatuses();


Console.WriteLine("Printing using DeliveryReport:");

DeliveryReport.PrintShipment(standardShipment);
DeliveryReport.PrintShipment(expressShipment);
DeliveryReport.PrintShipment(internationalShipment);


Console.WriteLine("==========================================");
Console.WriteLine("Insurance");
Console.WriteLine("==========================================");

Console.Write("Standard Shipment Insurance: ");
DeliveryReport.PrintInsurance(standardShipment);

Console.Write("Express Shipment Insurance: ");
DeliveryReport.PrintInsurance(expressShipment);

Console.Write("International Shipment Insurance: ");
DeliveryReport.PrintInsurance(internationalShipment);

Console.WriteLine("==========================================");
Console.WriteLine("Printing Using ITrackable[]...");
Console.WriteLine("==========================================");

ITrackable[] trackableShipments =
{
    standardShipment,
    expressShipment,
    internationalShipment
};

foreach (ITrackable shipment in trackableShipments)
{
    Console.WriteLine(shipment.GetTrackingStatus());
}

Console.WriteLine("==========================================");
Console.WriteLine("Printing Using IInsurable[]...");
Console.WriteLine("==========================================");

IInsurable[] insurableShipments =
{
    standardShipment,
    expressShipment,
    internationalShipment
};

foreach (IInsurable shipment in insurableShipments)
{
    Console.WriteLine($"{shipment.CalculateInsurance():F2} EGP");
}

Console.WriteLine("==========================================");
Console.WriteLine(
    "Interface Polymorphism Demonstrated Successfully."
);

#endregion
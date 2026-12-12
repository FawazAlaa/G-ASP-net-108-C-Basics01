#region Question 1
//Part 01 — Theoretical Questions
//Q1 Object Copying
//a) What happens when you assign one object variable to another object variable?
//When you assign one object variable to another object variable, you are copying the reference of the object, not the actual object itself.
//This means that both variables will point to the same object in memory. Any changes made to the object through one variable will be reflected when accessed through the other variable,
//as they both refer to the same instance of the object.
//b) Does assigning one object to another create a new object? Explain.
//No, assigning one object to another does not create a new object. Instead, it copies the reference of the existing object to the new variable.
//c) What is the difference between copying an object and copying its reference?
//Copying an object creates a new instance of the object with the same values,
//while copying its reference means that both variables point to the same object in memory.
//Q2 Shallow Copy vs Deep Copy
//a) What is a Shallow Copy?
//A shallow copy creates a new object that is a copy of the original object, but it only copies the values of the fields of the original object.
//b) What is a Deep Copy?
//A deep copy creates a new object that is a complete copy of the original object, including all nested objects.
//c) What happens to reference-type members when a Shallow Copy is created?
//When a shallow copy is created, the reference-type members are copied by reference, meaning both the original and the copy point to the same memory location.
//d) What happens to reference-type members when a Deep Copy is created?
//When a deep copy is created, the reference-type members are also copied, creating new instances of the nested objects.
//e) Give one situation where Deep Copy would be safer than Shallow Copy.
//A deep copy would be safer than a shallow copy when dealing with objects that contain mutable reference-type fields, as it ensures that changes to the nested objects in one instance do not affect the other instance.

//Q3 Static Members
//a) What is a static field, and how is it different from an instance field?
//A static field is a variable that belongs to the class itself rather than to any specific instance of the class. It is shared among all instances of the class,
//meaning that there is only one copy of the static field for the entire class.
//b) What is a static method? Can a static method directly access instance members?
//A static method is a method that belongs to the class itself rather than to any specific instance of the class. It can be called without creating an instance of the class.   
//c) What is a static constructor, and when is it executed?
//A static constructor is a special constructor that is used to initialize static members of a class. It is executed only once, when the class is first accessed or loaded into memory.
//d) What is a static class? Can you create an object from a static class?
//A static class is a class that cannot be instantiated and can only contain static members. You cannot create an object from a static class,
//as it is designed to provide utility methods or constants that are accessible without creating an instance of the class.

//Q4 Extension Methods
//a) What is an Extension Method?
//An extension method is a special kind of static method that allows you to "add" new methods to existing types without modifying the original type or creating a new derived type.
//b) What keyword must be used in the first parameter of an extension method?
//The first parameter of an extension method must be preceded by the "this" keyword, which indicates that the method is an extension method for the type specified in that parameter.
//c) Where must an extension method be declared?
//Extension methods must be declared in a static class.
//d) Can an extension method access private members of the class it extends ?
//No, an extension method cannot access private members of the class it extends, as it is a static method and does not have access to the instance members of the class.

//Q5 Partial Classes and Partial Methods
//a) What is a Partial Class?
//A partial class is a class that can be split into multiple files, 
//allowing developers to organize and manage large classes more effectively. Each part of the partial class can contain different members, and when compiled, all parts are combined into a single class definition.
//b) Why would a developer split one class into multiple files?
//A developer might split one class into multiple files to improve code organization, maintainability, and readability, especially for large classes with many members. It allows different team members to work on different parts of the class simultaneously without causing conflicts.
//c) What is a Partial Method?
//A partial method is a method that is declared in one part of a partial class and implemented in another part. If no implementation is provided, the method is ignored during compilation.
//d) What happens if a declared partial method has no implementation?
//If a declared partial method has no implementation, it will be ignored during compilation.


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
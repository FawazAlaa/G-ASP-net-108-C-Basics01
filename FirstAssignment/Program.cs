#region Question 1
//Overloading, Overriding, and Binding
//a) What is the difference between Method Overloading and Method Overriding?
//Method overloading is when multiple methods have the same name but different parameters, 
//either in their number, type, or order.
//Method overriding is when a derived class changes the implementation of an inherited method while 
//maintaining the same method name and parameter signature.
//b) What is the difference between Static Binding and Dynamic Binding?
//The method to be called is determined at compile time, based on the declared types and method signatures.
//The method implementation to be executed is determined at runtime, based on the actual type of the object.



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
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

//Q2
//a) a) What is the purpose of the sealed keyword when applied to a class?
//The sealed keyword, when applied to a class, prevents any other class from inheriting from it,
//effectively stopping the inheritance chain at that point.
//b) What is the difference between a sealed class and a sealed method?
//Sealed class: A sealed class cannot be inherited by any other class. It is the final class in the inheritance hierarchy.
//Sealed method: A sealed method is a method that cannot be overridden in any derived class.
//c) Can a sealed method be overridden? Why?
//No, a sealed method cannot be overridden. The purpose of sealing a method is to prevent further overriding in derived classes, ensuring that the implementation remains unchanged in the inheritance hierarchy.

#endregion
#region Question2 



#endregion
#region Question 3
using Main;

DeliveryCenter deliveryCenter = new DeliveryCenter();

Console.WriteLine("Enter delivery center name:");
deliveryCenter.Name = Console.ReadLine() ?? "";

for (int i = 0; i < 3; i++)
{
    if (i == 0)
        Console.WriteLine("Enter Standard Shipment details:");
    else if (i == 1)
        Console.WriteLine("Enter Express Shipment details:");
    else
        Console.WriteLine("Enter International Shipment details:");

    Console.WriteLine("Tracking Code:");
    string trackingCode = Console.ReadLine() ?? "";

    Console.WriteLine("Description:");
    string description = Console.ReadLine() ?? "";

    Console.WriteLine("Weight:");
    decimal weight = decimal.Parse(Console.ReadLine()!);

    Console.WriteLine("Delivery Fee:");
    decimal deliveryFee = decimal.Parse(Console.ReadLine()!);

    Console.WriteLine("City:");
    string city = Console.ReadLine() ?? "";

    Console.WriteLine("Street:");
    string street = Console.ReadLine() ?? "";

    Console.WriteLine("Building Number:");
    int buildingNumber = int.Parse(Console.ReadLine()!);

    DeliveryAddress address = new DeliveryAddress(
        city, street, buildingNumber
    );

    Shipment shipment;

    if (i == 0)
    {
        shipment = new StandardShipment(
            trackingCode, description,
            weight, deliveryFee, address
        );
    }
    else if (i == 1)
    {
        Console.WriteLine("Extra Fee:");
        decimal extraFee = decimal.Parse(Console.ReadLine()!);

        shipment = new ExpressShipment(
            trackingCode, description,
            weight, deliveryFee, address, extraFee
        );
    }
    else
    {
        Console.WriteLine("Customs Fee:");
        decimal customsFee = decimal.Parse(Console.ReadLine()!);

        Console.WriteLine("Destination Country:");
        string destinationCountry = Console.ReadLine() ?? "";

        shipment = new InternationalShipment(
            trackingCode, description,
            weight, deliveryFee, address,
            customsFee, destinationCountry
        );
    }

    deliveryCenter.AddShipment(shipment); //lma ya5las yezwod w ba3d kda ye5osh fe i=1 o ba3d kda 2 w add
}

Console.WriteLine($"All shipments in {deliveryCenter.Name}:");
deliveryCenter.PrintAllShipments();

// Search for a shipment
Console.WriteLine("Enter tracking code to search:");
string searchCode = Console.ReadLine() ?? "";

Shipment? foundShipment = deliveryCenter[searchCode];

if (foundShipment != null)
{
    foundShipment.PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}

Console.WriteLine("Enter tracking code to remove:");
string removeCode = Console.ReadLine() ?? "";

if (deliveryCenter.RemoveShipment(removeCode))
{
    Console.WriteLine("Shipment removed successfully.");
}
else
{
    Console.WriteLine("Shipment not found.");
}

Console.WriteLine("Remaining shipments:");
deliveryCenter.PrintAllShipments();






#endregion
#region Question 1
//Answer the following questions:
//a) What is the difference between a class and a struct?
//class is a reference type , while struct is a value type. This means that when you create an instance of a class, 
//it is stored on the heap and accessed through a reference, 
//while an instance of a struct is stored on the stack and accessed directly. 
//Classes support inheritance, while structs do not. 
//Additionally, classes can have destructors and finalizers, while structs cannot. new not in course but i added it 

//b) Why are classes more suitable than structs for large applications?
//Classes are generally more suitable than structs for complex objects in large applications
//because they offer more flexibility,
//support inheritance, and avoid unnecessary copying of large amounts of data.

#endregion
#region Question2 
//a) Which class is the parent class? Shipment
//b) Which class is the child class? ExpressShipment
//c) What members are inherited by ExpressShipment? TrackingCode
//d) Why is inheritance better than duplicating the same code in multiple classes? it promotes code reusability, maintainability, and consistency.



#endregion
#region Question 3


//DeliveryAddress newAddress = new DeliveryAddress("Alexnadria", "2034", 4);

//DeliveryAddress newAddress01 = newAddress;
//newAddress01.city = "Cairo";
//newAddress01.street = "2000";
//newAddress01.BuildingNumber = 1;

//Console.WriteLine(newAddress);
//Console.WriteLine( "Well cairo one is " + newAddress01);
//public struct DeliveryAddress
//{
//    public string city;
//    public string street;
//    public int BuildingNumber;


//    public DeliveryAddress(string city, string street, int BuildingNumber)
//    {
//        this.city = city;
//        this.street = street;
//        this.BuildingNumber = BuildingNumber;
//    }

//    public override string ToString()
//    {
//        return $"FullAddress:{city} {street} {BuildingNumber}";
//    }
//}

#endregion
#region Question 4
DeliveryCenter deliveryCenter = new DeliveryCenter();

string trackingCode = "";
string description = "";
double weight = 0;
decimal deliveryFee = 0;

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"Enter shipment {i + 1} details:");

    Console.WriteLine("Tracking Code:");
    trackingCode = Console.ReadLine();

    Console.WriteLine("Description:");
    description = Console.ReadLine();

    Console.WriteLine("Weight:");
    weight = double.Parse(Console.ReadLine());

    Console.WriteLine("Delivery Fee:");
    deliveryFee = decimal.Parse(Console.ReadLine());


    DeliveryAddress address = new DeliveryAddress(
        "Alexandria", "Main Street", 10
    );


    Shipment shipment = new Shipment(
        trackingCode,
        description,
        weight,
        deliveryFee,
        address
    );

    deliveryCenter.AddShipment(shipment);
}

for (int i = 0; i < 3; i++)
{
    Shipment? shipment = deliveryCenter[i];

    if (shipment != null)
    {
        shipment.PrintShipment();
    }
}


Console.WriteLine("Enter tracking code to search:");

string? searchCode = Console.ReadLine();


if (!string.IsNullOrWhiteSpace(searchCode))
{
    Shipment? shipment = deliveryCenter[searchCode];

    if (shipment != null)
        shipment.PrintShipment();
    else
        Console.WriteLine("Shipment not found.");
}
else
{
    Console.WriteLine("Shipment not found.");
}

public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];

    public Shipment? this[int index]
    {
        get
        {
            if (index < 0 || index >= shipments.Length)
            {
                return null;
            }

            return shipments[index];
        }

        set
        {
            if (index < 0 || index >= shipments.Length)
            {
                return;
            }

            shipments[index] = value;
        }
    }
    public Shipment? this[string trackingCode]
    {
        get
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null &&
                    shipment.TrackingCode == trackingCode)
                {
                    return shipment;
                }
            }

            return null;
        }
    }
    public bool AddShipment(Shipment shipment)
    {
        if (shipment == null)
            return false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }
}

public class Shipment
{
    // Private fields
    private string _trackingCode = "";
    private string _description = "";
    private double _weight;
    private decimal _deliveryFee;

    // Public properties
    public string TrackingCode
    {
        get
        {
            return _trackingCode;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Tracking Code");
                return;
            }

            _trackingCode = value;
        }
    }

    public string Description
    {
        get
        {
            return _description;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Description");
                return;
            }

            _description = value;
        }
    }

    public double Weight
    {
        get
        {
            return _weight;
        }
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid Weight");
                return;
            }

            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get
        {
            return _deliveryFee;
        }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Invalid Delivery Fee");
                return;
            }

            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination;
    public decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + ((decimal)Weight * 5);
        }
    }


    public Shipment(string trackingCode)
    : this(
        trackingCode,
        "Unknown",
        1,
        50m,
        new DeliveryAddress("Alexandria", "2034", 4))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        double weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            Console.WriteLine("Invalid tracking code");

        if (string.IsNullOrWhiteSpace(description))
            Console.WriteLine("Invalid description");

        if (weight <= 0)
            Console.WriteLine("Invalid weight");

        if (deliveryFee <= 0)
            Console.WriteLine("Invalid delivery fee");

        this.TrackingCode = trackingCode;
        this.Description = description;
        this.Weight = weight;
        this.DeliveryFee = deliveryFee;
        this.Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
        {
            this.DeliveryFee = newFee;
        }
        else
        {
            Console.WriteLine("Invalid delivery fee");
        }
    }
    public void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }
}

public struct DeliveryAddress
{
    public string city;
    public string street;
    public int BuildingNumber;


    public DeliveryAddress(string city, string street, int BuildingNumber)
    {
        this.city = city;
        this.street = street;
        this.BuildingNumber = BuildingNumber;
    }

    public override string ToString()
    {
        return $"FullAddress:{city} {street} {BuildingNumber}";
    }
}

#region Question 1
//Answer the following questions:
//a) What is the difference between a class and a struct?
//Classes are reference types, while structs are value types. Class variables hold references to objects, 
//while struct variables hold their values directly.
//while an instance of a struct is stored on the stack and accessed directly. 
//Classes support inheritance, while structs do not. 
//Additionally, Struct: Always has an implicit parameterless constructor that initializes its fields to their default values, even if you define another constructor with parameters.
//Class: Gets an implicit parameterless constructor only if you haven't defined any constructors yourself. 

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

//Classes<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<<
public class DeliveryCenter
{
    public string Name { get; set; } = "";
    private Shipment?[] shipments = new Shipment?[20];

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

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] != null &&
                shipments[i].TrackingCode == trackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        foreach (Shipment? shipment in shipments)
        {
            if (shipment != null)
            {
                shipment.PrintShipment();
            }
        }
    }
}

public class Shipment
    
{
    // Private fields
    private string _trackingCode = "";
    private string _description = "";
    private decimal _weight;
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

    public decimal Weight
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
    public virtual decimal EstimatedCost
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
        decimal weight,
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


public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}

public class ExpressShipment : Shipment
{
    private decimal _extraFee;
    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination , decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        this.ExtraFee = extraFee;
    }
    public decimal ExtraFee
    {
        get
        {
            return _extraFee;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Invalid Extra Fee");
                return;
            }
            _extraFee = value;
        }
    }
    //This is what we have taken in the course but for true override we have to use something that is not in the course yet which is
    //the override keyword and we have to make the EstimatedCost property in the Shipment class virtual
    //and then we can override it here in the ExpressShipment class
    //public  decimal OverrideEstimatedCost
    //{
    //    get
    //    {
    //        return base.EstimatedCost + ExtraFee;
    //    }
    //}
    public override decimal EstimatedCost
    {
        get
        {
            return base.EstimatedCost + ExtraFee;
        }
    }
}

public class InternationalShipment : Shipment
{
    private decimal _customsFee;
    private string _destinationCountry;
    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal customsFee, string destinationCountry)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        this.CustomsFee = customsFee;
        this.DestinationCountry = destinationCountry;
    }
    public decimal CustomsFee
    {
        get
        {
            return _customsFee;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Invalid Customs Fee");
                return;
            }
            _customsFee = value;
        }
    }
    public string DestinationCountry
    {
        get
        {
            return _destinationCountry;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Invalid Destination Country");
                return;
            }
            _destinationCountry = value;
        }
    }
    public override decimal EstimatedCost
    {
        get
        {
            return base.EstimatedCost + CustomsFee;
        }
    }


}

#endregion
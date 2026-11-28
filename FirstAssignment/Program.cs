#region Question 1
//public struct DeliveryAddress
//{
//    public string City;
//    public string Street;
//}
//public class Customer
//{
//    public string Name;
//}

//Consider the following code:
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//When a DeliveryAddress struct variable is copied into another variable, a separate copy of its value is created. Modifying the copy does not affect the original variable.
//b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
//here is it modified because as it is a ref value it takes the ref where it is created Therefore, modifying the object's properties through either variable affects the same object
//, and the changes are visible through both variables.

#endregion
#region Question2 
//public class Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal DeliveryFee;
//}
//a) Identify at least three problems with this design from an encapsulation perspective.
//1.No restriction on direct access to internal state
//2.No controlled access through properties (getters/setters) 
//3. No validation or protection of business rules anything can be null or zero 
//b) How can private fields and public properties improve this design ?
//Private fields and public properties improve encapsulation by preventing direct access to an object's internal state. Public properties provide controlled access through getters and setters,
//allowing validation of values and restricting modifications when necessary meaning will ssolve all porblems wrote in A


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

#endregion
#region Question 5
//Console.WriteLine((int)Genre.Fiction);
//Console.WriteLine((int)Genre.NonFiction);
//Console.WriteLine((int)Genre.Science);



#endregion
#region Question 6
//Given int genreNumber = 1;, cast it into a Genre value and print the result.
//int genreNumber = 1;
//Genre genre = (Genre)genreNumber;
//Console.WriteLine(genre);

#endregion

#region Question 7
//Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
//Genre genre = Genre.Fiction;
//Console.WriteLine(genre.ToString());

#endregion


#region Question 8
//Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
//print the result.
//string genreText = "Science";

//Console.WriteLine( Enum.Parse<Genre>(genreText));

#endregion


#region Question 9
//Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
//attempt the conversion. Print "Unknown genre" if it fails.
//string genreText = "Mystery";

//bool isValid = Enum.TryParse<Genre>(genreText, out Genre genre);

//if (isValid)
//{
//    Console.WriteLine(genre);
//}
//else
//{
//    Console.WriteLine("Unknown genre");
//}

#endregion




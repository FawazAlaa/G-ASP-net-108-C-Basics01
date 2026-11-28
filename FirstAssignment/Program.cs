
Member member = new Member();

int id;

do
{
    Console.Write("Enter Id: ");
} while (int.TryParse(Console.ReadLine(), out id) || id <= 0);

member.Id = id;
Console.WriteLine("--------------------------------");

string? name;

do
{
    Console.Write("Enter Name: ");
    name = Console.ReadLine();
} while (name == null);

member.Name = name;
Console.WriteLine("--------------------------------");

int age;

do
{
    Console.Write("Enter Age: ");
} while (!int.TryParse(Console.ReadLine(), out age) || age < 16 || age > 50);

member.Age = age;
Console.WriteLine("--------------------------------");
int genderChoice;

do
{
    Console.WriteLine("Choose Gender:");
    Console.WriteLine("1. Male");
    Console.WriteLine("2. Female");
    Console.Write("Choice: ");
} while (!int.TryParse(Console.ReadLine(), out genderChoice)
         || genderChoice < 1 || genderChoice > 2);

member.Gender = (Gender)genderChoice;
Console.WriteLine("--------------------------------");

int membershipChoice;

do
{
    Console.WriteLine("Choose Membership Type:");
    Console.WriteLine("1. Standard");
    Console.WriteLine("2. Premium");
    Console.Write("Choice: ");
} while (!int.TryParse(Console.ReadLine(), out membershipChoice)
         || membershipChoice < 1 || membershipChoice > 2);

member.MembershipType = (MembershipType)membershipChoice;

if (member.MembershipType == MembershipType.Standard)
{
    member.MembershipPrice = 500;
}
else
{
    member.MembershipPrice = 700;
}

Console.WriteLine();
Console.WriteLine("===== Member Data =====");
Console.WriteLine($"Id: {member.Id}");
Console.WriteLine($"Name: {member.Name}");
Console.WriteLine($"Age: {member.Age}");
Console.WriteLine($"Gender: {member.Gender.ToString().ToLower()}");
Console.WriteLine($"Membership: {member.MembershipType}");
Console.WriteLine($"Membership Price: {member.MembershipPrice}");

public enum Gender
{
    Male = 1,
    Female = 2
}

public enum MembershipType
{
    Standard = 1,
    Premium = 2
}

public class Member
{
    public int Id;
    public string Name = "";
    public int Age;
    public Gender Gender;
    public MembershipType MembershipType;
    public decimal MembershipPrice;
}

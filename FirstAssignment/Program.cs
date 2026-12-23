
#region Exercise 1
using System;
using System.Collections.Generic;

List<int> grades = new List<int>()
{
    85, 92, 78, 95, 88, 70, 100, 65
};


Console.WriteLine(string.Join(", ", grades));
Console.WriteLine($"Count: {grades.Count}");
Console.WriteLine($"First Grade: {grades[0]}");
Console.WriteLine($"Last Grade: {grades[grades.Count - 1]}");

grades.Sort();

Console.WriteLine($"Sorted: {string.Join(", ", grades)}");

Predicate<int> above90 = grade => grade > 90;

int firstGrade = grades.Find(above90);

Console.WriteLine($"First grade above 90: {firstGrade}");

Predicate<int> isFailing = grade => grade < 75;

List<int> failingGrades = grades.FindAll(isFailing);

Console.WriteLine($"Failing Grades: {string.Join(", ", failingGrades)}");

grades.RemoveAll(isFailing);

Console.WriteLine($"Remaining Grades: {string.Join(", ", grades)}");

bool hasPerfectGrade = grades.Exists(grade => grade == 100);

Console.WriteLine($"Contains grade 100: {hasPerfectGrade}");

List<string> formattedGrades =
    grades.ConvertAll(grade => $"Grade: {grade}");

Action<string> printGrade = grade => Console.WriteLine(grade);

formattedGrades.ForEach(printGrade);

#endregion
#region Question2 
#region Exercise 2

SortedList<int, string> leaderboard = new SortedList<int, string>()
{
    { 500, "Ahmed" },
    { 200, "Sara" },
    { 800, "Ali" },
    { 350, "Mona" }
};

foreach (KeyValuePair<int, string> player in leaderboard)
{
    Console.WriteLine($"{player.Key}: {player.Value}");
}

Console.WriteLine($"First Key: {leaderboard.Keys[0]}");
Console.WriteLine($"First Value: {leaderboard.Values[0]}");

Console.WriteLine($"Score 500 exists: {leaderboard.ContainsKey(500)}");
if (leaderboard.TryGetValue(999, out string? playerName))
{
    Console.WriteLine(playerName);
}
else
{
    Console.WriteLine("Player not found");
}
leaderboard.Remove(200);

Console.WriteLine("Updated Leaderboard:");

foreach (var player in leaderboard)
{
    Console.WriteLine($"{player.Key}: {player.Value}");
}

#endregion
#endregion
#region Question 15
//What is covariance? Explain the 'out' keyword.
//Covariance is a concept in generics that allows you to use a more derived type than originally specified.
//It enables you to assign an object of a more derived type to a variable of a less derived type.
//The out keyword specifies that the generic type parameter T is intended to be used as an output type rather than a direct input parameter.
//However, not every method has to return T.
#endregion
#region Question 16
//What is contravariance? Explain the 'in' keyword.
//Contravariance is the opposite of covariance.
//It allows a generic interface or delegate with a base reference type to be assigned to one with a derived reference type.
//The in keyword specifies that the generic type parameter can be used as a direct input parameter, but not directly as a return type.
#endregion
#region Question 17
//What is the difference between covariance and contravariance ?
//Covariance allows you to assign a derived to a base type, while contravariance allows you to assign a base to a derived type.
//meaning that covariance is used for output scenarios, while contravariance is used for input scenarios.
#endregion
#region Question 18
//Q18: How do static members work in generic types?

//// Static members in generic types belong to the constructed
// generic type rather than individual instances.
// Each distinct constructed generic type has its own copy
// of static fields. Static members may use the generic type
// parameter T, but they are not required to.
#endregion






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
#region Exercise 3

Dictionary<string, string> phoneBook =
    new Dictionary<string, string>()
{
    { "Ahmed", "01011111111" },
    { "Sara", "01022222222" },
    { "Ali", "01033333333" },
    { "Mona", "01044444444" }
};

phoneBook["Omar"] = "01055555555";

try
{
    phoneBook.Add("Ahmed", "01099999999");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

bool added = phoneBook.TryAdd("Ahmed", "01099999999");

Console.WriteLine($"Contact added: {added}");


if (phoneBook.TryGetValue("Mohamed", out string? phoneNumber))
{
    Console.WriteLine(phoneNumber);
}
else
{
    Console.WriteLine("Contact does not exist");
}

string result = phoneBook.GetValueOrDefault(
    "Mohamed", "Not Found"
);

Console.WriteLine(result);


Console.WriteLine($"Names: {string.Join(", ", phoneBook.Keys)}");

Console.WriteLine($"Numbers: {string.Join(", ", phoneBook.Values)}");

#endregion

#region Exercise 4

HashSet<string> emails = new HashSet<string>(
    StringComparer.OrdinalIgnoreCase
);

emails.Add("ahmed@test.com");
emails.Add("AHMED@test.com");
emails.Add("sara@test.com");
emails.Add("Sara@Test.Com");

Console.WriteLine($"Email Count: {emails.Count}");

Console.WriteLine(string.Join(", ", emails));

HashSet<int> setA = new HashSet<int>() { 1, 2, 3, 4, 5 };
HashSet<int> setB = new HashSet<int>() { 4, 5, 6, 7, 8 };

HashSet<int> union = new HashSet<int>(setA);

union.UnionWith(setB);

Console.WriteLine($"Union: {string.Join(", ", union)}");

HashSet<int> intersection = new HashSet<int>(setA);

intersection.IntersectWith(setB);

Console.WriteLine(
    $"Intersection: {string.Join(", ", intersection)}"
);

HashSet<int> difference = new HashSet<int>(setA);

difference.ExceptWith(setB);

Console.WriteLine(
    $"Difference: {string.Join(", ", difference)}"
);

HashSet<int> subset = new HashSet<int>() { 1, 2 };

Console.WriteLine($"Is Subset: {subset.IsSubsetOf(setA)}");

#endregion


#region Exercise 5

Queue<string> printQueue = new Queue<string>();

printQueue.Enqueue("Report.pdf");
printQueue.Enqueue("Invoice.pdf");
printQueue.Enqueue("Letter.docx");
printQueue.Enqueue("Resume.pdf");
printQueue.Enqueue("Photo.jpg");

Console.WriteLine(string.Join(", ", printQueue));
Console.WriteLine($"Count: {printQueue.Count}");
Console.WriteLine($"Next Document: {printQueue.Peek()}");

while (printQueue.Count > 0)
{
    string document = printQueue.Dequeue();

    Console.WriteLine($"Printing: {document}");
}


if (printQueue.TryDequeue(out string? nextDocument))
{
    Console.WriteLine($"Printing: {nextDocument}");
}
else
{
    Console.WriteLine("The queue is empty");
}

#endregion

#region Exercise 6

Stack<string> browserHistory = new Stack<string>();

browserHistory.Push("google.com");
browserHistory.Push("github.com");
browserHistory.Push("stackoverflow.com");
browserHistory.Push("youtube.com");
browserHistory.Push("claude.ai");

Console.WriteLine($"Current Page: {browserHistory.Peek()}");
for (int i = 0; i < 3; i++)
{
    string page = browserHistory.Pop();

    Console.WriteLine($"Leaving: {page}");
}

Console.WriteLine($"Current Page: {browserHistory.Peek()}");
browserHistory.Clear();

if (browserHistory.TryPop(out string? previousPage))
{
    Console.WriteLine(previousPage);
}
else
{
    Console.WriteLine("Browser history is empty");
}

#endregion
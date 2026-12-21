namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            int points = 10;
            points += 5; 
            points *= 2;
            Console.WriteLine($"Final points: {points}");

            bool atleast25 = points >= 25;
            Console.WriteLine($"At least 25 points: {atleast25}");

            int afterPost = points++;
            Console.WriteLine($"points ++ returned {afterPost}, points is now: {points}");

            int afterPre = ++points;
            Console.WriteLine($"++points returned {afterPre}, points is now: {points}");


            Console.WriteLine("============ Task 1 completed============-");

            // ---- Task 2 ----
int marks = 72;                  // TODO 1: change these two values to test
int attendance = 80;

// TODO 2: grade A for 80+, B for 65–79, C for 50–64, otherwise Fail
string grade = "";
if (marks >= 80)
{
    grade = "A";
}
else if (marks >= 65)
{
    grade = "B";
}
else if (marks >= 50)
{
    grade = "C";
}
else
{
    grade = "Fail";
}

// TODO 3: eligible when marks >= 50 AND attendance >= 75
bool isEligible = false;
if (marks >= 50 && attendance >= 75)
{
    isEligible = true;
}
Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
Console.WriteLine($"Grade: {grade}");
Console.WriteLine($"Pass eligible: {isEligible}");


Console.WriteLine("============ Task 2 completed============-");

// ---- Task 3 ----
int choice = 2;                  // TODO 1: test with 1, 3 and 9
Console.WriteLine("Library Menu");
Console.WriteLine("1. Borrow   2. Return   3. Renew");
Console.WriteLine($"Selected choice: {choice}");

// TODO 2: switch on choice with cases 1, 2, 3 and a default
switch (choice)
{
    case 1:
        Console.WriteLine("You selected Borrow.");
        break;
    case 2:
        Console.WriteLine("You selected Return.");
        break;
    case 3:
        Console.WriteLine("You selected Renew.");
        break;
    default:
        Console.WriteLine("Invalid choice.");
        break;
}



string? userName = null;      

// TODO 3: ?? displays "Guest"
string displayName = userName ?? "Guest";  
Console.WriteLine($"Display name: {displayName}");

// TODO 4: ??= assigns "Guest" only when userName is null
userName ??= "Guest";
Console.WriteLine($"userName after ??=: {userName}");
  

Console.WriteLine("============ Task 3 completed============-");
// ---- Task 4 ----
int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
int total = 0;

// TODO 2: foreach — print each value and add it to total
Console.WriteLine("Daily attendance:");
foreach (int present in dailyAttendance)
{
    Console.WriteLine($"  {present}");
    total += present;
}
Console.WriteLine($"Total attendance: {total}");

// TODO 3: for — print "Day 1: 20" through "Day 5: 23"
for (int i = 0; i < dailyAttendance.Length; i++)
{
    Console.WriteLine($"Day {i + 1}: {dailyAttendance[i]}");
}
// TODO 4: while — count down from 3 to 1

int countdown = 3;
while (countdown >= 1)
{
    Console.WriteLine(countdown);
    countdown--;
}

// TODO 5: do-while — print "Attendance recorded" once with runAgain = false
bool runAgain = false;
do
{
    Console.WriteLine("Attendance recorded");
}
while (runAgain);

Console.WriteLine("============ Task 4 completed============-");

// ---- Task 6 ----
// TODO 1: ask for two integers with Console.ReadLine()

Console.Write("Enter the first integer: ");
string firstInput = Console.ReadLine() ?? "";
Console.Write("Enter the second integer: ");
string secondInput = Console.ReadLine() ?? "";

// TODO 2: inside try, int.Parse both inputs and divide first by second

try
{
    int first = int.Parse(firstInput);
    int second = int.Parse(secondInput);
    int result = first / second;
    Console.WriteLine($"Result: {result}");
}

// TODO 3: catch FormatException and DivideByZeroException separately

catch (FormatException)
{
    Console.WriteLine("Error: please enter whole numbers only.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Error: cannot divide by zero.");
}

// TODO 4: finally prints "Calculation complete"

finally
{
    Console.WriteLine("Calculation complete");
}

        }
    }
}



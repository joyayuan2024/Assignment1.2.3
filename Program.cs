using System.Reflection.Metadata.Ecma335;
using System.Xml.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

bool calculations = true;
while (calculations)
{
    Console.WriteLine("Welcome to the caculation menu");
    Console.WriteLine("Press 1 for addition");
    Console.WriteLine("Press 2 for subtraction");
    Console.WriteLine("Press 3 for multification");
    Console.WriteLine("Press 4 for division");
    Console.WriteLine("Press 5 to exit menu");
    Console.WriteLine("Please choose option (1-5):");


string choice = Console.ReadLine();
    if (choice == "5")
    {
        Console.WriteLine("Exiting the menu, goodbye!");
        break;
    }


    Console.WriteLine("Please enter the first number:");
    double num1 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Please enter the second number");
    double num2 = Convert.ToDouble(Console.ReadLine());

switch (choice)

{
    case "1":
        Console.WriteLine($"Result is {num1} + {num2} = {num1 + num2}"); 
        break;
    case "2":
        Console.WriteLine($"Result is {num1} - {num2} = {num1 - num2}"); 
        break;
    case "3":
        Console.WriteLine($"Result is {num1} * {num2} = {num1 * num2}");
        break;
    case "4":
        if (num2 != 0)
        Console.WriteLine($"Result is {num1} / {num2} = {num1 / num2}");
        else
        Console.WriteLine("Error: division by 0 is invalid");
        break;
}

Console.WriteLine("Do you want to continue? (y/n)");
string continueinput = Console.ReadLine();
if (continueinput == "y")
{
    calculations = true;
}
else
    Console.WriteLine("Thank you for using the calculator!");
}






// See https://aka.ms/new-console-template for more information
using System;

Console.WriteLine("Hello World!");
Console.WriteLine("Input the first number: ");
int number1 = int.Parse(Console.ReadLine());
Console.WriteLine("Input the second number: ");
int number2 = int.Parse(Console.ReadLine());


Console.WriteLine("What do You want to do with these numbers?");
Console.WriteLine("[A]dd");
Console.WriteLine("[S]ubtract");
Console.WriteLine("[M]ultiply");

string userChoice = Console.ReadLine().ToUpper();

    if (userChoice == "A")
{
    Console.WriteLine($"Your total added amount is: {number1 + number2}");
}
    else if (userChoice == "S")
{
    Console.WriteLine($"Your total subtracted amount is: {number1 - number2}");
}
    else if (userChoice == "M")
{
    Console.WriteLine($"Your total multiplied amount is: {number1 * number2}");
}   
    else if (userChoice != "A" && userChoice != "S" && userChoice != "M")
{
    Console.WriteLine("Invalid input, please try again...");
}

Console.WriteLine("Press any key to close the program...");
Console.ReadLine();
Environment.Exit(0);
    
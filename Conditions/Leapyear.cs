using System;
namespace Conditions;
public class LeapYear
{
    public static void Leap()
    {
        Console.WriteLine("Enter the year: ");
        int year = int.Parse(Console.ReadLine());
        if (year % 4 == 0 && year % 100 != 0 || year % 400 == 0)
        {
            Console.WriteLine("Its is a leap year");
        }
        else
        {
            Console.WriteLine("Its not a leap year");
        }
    }
}
using System;
namespace Conditions;
public class MaxClass
{
    public static void Maxc()
    {
        Console.WriteLine("Enter num 1: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter num 2: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter num 3: ");
        int num3 = int.Parse(Console.ReadLine());
        if (num1 > num2)
        {
            if(num1>num3)
            {
                Console.WriteLine("number 1 is the greater");
            }
            else
            {
                Console.WriteLine("number 3 is the greater");
            }
        }
        else
        {
            if(num2>num3)
            {
                Console.WriteLine("number 2 is the greater");
            }
            else
            {
                Console.WriteLine("number 3 is the greater");
            }
        }
    }
}
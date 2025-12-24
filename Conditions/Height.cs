using System;
namespace Conditions;
public class Height
{
    public static void CheckHeight()
    {
        Console.WriteLine("Enter teh height in cms: ");
        int height = int.Parse(Console.ReadLine());
        if (height < 150)
        {
            Console.WriteLine("Dwarf");
        }
        else if (height >= 150 && height < 165)
        {
            Console.WriteLine("Average");
        }
        else if (height >= 160 && height < 190)
        {
            Console.WriteLine("Tall");
        }
        else
        {
            Console.WriteLine("Abnormal");
        }

    }
}

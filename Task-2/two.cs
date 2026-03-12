using System;

class NumberType
{

    public static void CheckNumber(int b)
    {

        if (b > 0)
        {
            Console.WriteLine("number is positive");

        }
        else if (b < 0)
        {
            Console.WriteLine("number is negative");
        }
        else
        {
            Console.WriteLine("number is Zero");
        }
    }
}
using System;

class LeapYear
{
    public static void leapYear(int year)
    {
        if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0)){
            Console.WriteLine("it`s a leap year");
        }
        else
        {
            Console.WriteLine("not a leap year");
        }
    }
}
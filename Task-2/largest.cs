using System;

class LargestNum
{
    public static void Largest(int [] nums)
    {
        int largest = nums[0];
        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] > largest)
            {
                largest = nums[i];
            }
        }
        Console.WriteLine("Largest number is:"+largest);
    }
}
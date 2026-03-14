using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC01");

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        int count = numbers.Count(n => n % 2 == 0);

        Console.WriteLine("So luong so chan: " + count);
    }
}
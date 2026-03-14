using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC#01");

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var result = numbers.Where(n => n > 5);

        Console.WriteLine("So > 5:");
        foreach (var n in result)
            Console.Write(n + " ");
    }
}
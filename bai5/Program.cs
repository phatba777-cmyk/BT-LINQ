using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC01");

        List<int> numbers = new List<int> { 1, 2, 3 };

        var result = numbers.Select(n => n * n);

        Console.WriteLine("Binh phuong:");
        foreach (var n in result)
            Console.Write(n + " ");
    }
}
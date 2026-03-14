using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC01");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };

        var result = numbers
            .GroupBy(n => n)
            .OrderByDescending(g => g.Count())
            .First().Key;

        Console.WriteLine("So xuat hien nhieu nhat: " + result);
    }
}

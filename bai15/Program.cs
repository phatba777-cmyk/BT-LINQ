using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC01");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var result = numbers.Distinct();

        Console.WriteLine("Danh sach sau khi bo trung:");
        foreach (var n in result)
            Console.Write(n + " ");
    }
}
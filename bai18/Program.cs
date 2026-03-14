using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id;
    public string Name;
    public double Score;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("MSV:241505312228 - TenSV: Phat - Lop:225LTC01");

        List<Student> students = new List<Student>()
        {
            new Student{Id=1,Name="An",Score=8},
            new Student{Id=2,Name="Binh",Score=6},
            new Student{Id=3,Name="Chi",Score=9},
            new Student{Id=4,Name="Dung",Score=7}
        };

        var group = students.GroupBy(s =>
        {
            if (s.Score >= 8) return "Gioi";
            else if (s.Score >= 6) return "Kha";
            else return "Trung binh";
        });

        foreach (var g in group)
        {
            Console.WriteLine("Xep loai: " + g.Key);
            foreach (var s in g)
                Console.WriteLine(s.Name);
        }
    }
}
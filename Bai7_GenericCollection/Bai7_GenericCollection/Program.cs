//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> list = new List<int>();

        Console.WriteLine("Nhap 5 so:");
        for (int i = 0; i < 5; i++)
            list.Add(int.Parse(Console.ReadLine()));

        list.Sort();

        Console.WriteLine("Tang dan:");
        foreach (var n in list)
            Console.WriteLine(n);
    }
}
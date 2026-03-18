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

        int max = list[0];
        foreach (var n in list)
            if (n > max) max = n;

        Console.WriteLine("So lon nhat = " + max);
    }
}
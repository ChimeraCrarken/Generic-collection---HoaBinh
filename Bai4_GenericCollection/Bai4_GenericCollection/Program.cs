//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> { 1, 2, 3, 4, 5, 6 };

        int count = 0;
        foreach (var n in list)
            if (n % 2 == 0) count++;

        Console.WriteLine("So chan = " + count);
    }
}
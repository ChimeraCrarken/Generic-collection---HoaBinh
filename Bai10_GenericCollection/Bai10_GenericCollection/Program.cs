//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> { 3, 1, 5, 0, 9 };
        Console.WriteLine("Danh sach: ");
        foreach (var n in list)
            Console.Write(n + " ");

        int min = list[0];
        foreach (var n in list)
            if (n < min) min = n;

        Console.WriteLine("\n\nGia tri nho nhat trong list = " + min);
    }
}
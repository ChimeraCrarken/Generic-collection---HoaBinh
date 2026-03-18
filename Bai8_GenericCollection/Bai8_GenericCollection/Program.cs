//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> { 1, 2, 3, 4 };

        Console.WriteLine("Danh sach ban dau:");
        foreach (var n in list)
            Console.WriteLine(n);

        list.Reverse();

        Console.WriteLine("\nDanh sach sau khi dao nguoc:");
        foreach (var n in list)
            Console.WriteLine(n);
    }
}
//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> { 1, 2, 2, 3, 3, 4 };

        Console.WriteLine("Danh sach ban dau:");
        foreach (var n in list)
            Console.WriteLine(n);

        var result = list.Distinct();

        Console.WriteLine("\nDanh sach sau khi loai bo cac phan tu trung lap:");
        foreach (var n in result)
            Console.WriteLine(n);
    }
}
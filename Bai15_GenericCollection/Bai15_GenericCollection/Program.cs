//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>()
        {
            {"hello","xin chao"},
            {"book","sach"}
        };

        Console.Write("Nhap tu: ");
        string key = Console.ReadLine();

        if (dict.ContainsKey(key))
            Console.WriteLine("\nY nghia: " + dict[key]);
        else
            Console.WriteLine("\nKhong tim thay tu.");
    }
}
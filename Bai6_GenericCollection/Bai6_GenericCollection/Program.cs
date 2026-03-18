//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> list = new List<string> { "An", "Binh", "Chi" };

        Console.Write("Nhap ten: ");
        string name = Console.ReadLine();

        if (list.Contains(name))
            Console.WriteLine("Co ton tai");
        else
            Console.WriteLine("Khong ton tai");
    }
}
//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> list = new List<string> { "An", "Binh", "Chi" };

        Console.WriteLine("Danh sach ban dau:");
        foreach (var s in list)
            Console.WriteLine(s);

        Console.Write("\nNhap ten can xoa: ");
        string name = Console.ReadLine();

        list.Remove(name);

        Console.WriteLine("\nDanh sach sau khi xoa:");
        foreach (var s in list)
            Console.WriteLine(s);
    }
}
//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        List<int> list = new List<int>();

        int n;
        Console.Write("Nhập số lượng phần tử: ");
        n = int.Parse(Console.ReadLine());

        Console.WriteLine("\nNhập các phần tử:");
        for (int i = 0; i < n; i++)
            list.Add(int.Parse(Console.ReadLine()));

        var result = list
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First().Key;

        Console.Write("\nSố xuất hiện nhiều nhất trong danh sách là: ");
        Console.WriteLine(result);
    }
}
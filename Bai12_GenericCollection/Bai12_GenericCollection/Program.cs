//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

namespace Bai12_GenericCollection
{
    class Program
    {
        static void Main()
        {
            List<Student> list = new List<Student>()
            {
                new Student{Id=1,Name="An"},
                new Student{Id=2,Name="Binh"},
                new Student{Id=3,Name="Cuong"},
                new Student{Id=4,Name="Dung"},
                new Student{Id=5,Name="An"},
            };

            Console.Write("Nhap ten: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nDanh sach sinh vien co ten " + name + ":");
            foreach (var s in list)
                if (s.Name == name)
                    Console.WriteLine(s.Id + " " + s.Name);
        }
    }
}
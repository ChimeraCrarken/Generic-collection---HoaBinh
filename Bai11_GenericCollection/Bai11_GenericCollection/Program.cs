//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

namespace Bai11_GenericCollection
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
                new Student{Id=4,Name="Dung"}
            };

            Console.WriteLine("Danh sach sinh vien:");
            foreach (var s in list)
                Console.WriteLine(s.Id + " " + s.Name);
        }
    }
}
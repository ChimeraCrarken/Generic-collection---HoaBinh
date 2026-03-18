//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

namespace Bai14_GenericCollection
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

            Console.WriteLine("Danh sach sinh vien:");
            foreach (Student student in list)
                Console.WriteLine("Id: " + student.Id + " | Name: " + student.Name);

            Console.Write("\nNhap ID: ");
            int id = int.Parse(Console.ReadLine());

            list.RemoveAll(s => s.Id == id);

            Console.WriteLine("\nDanh sach sinh vien sau khi xoa:");
            foreach (var student in list)
                Console.WriteLine("Id: " + student.Id + " | Name: " + student.Name);
        }
    }
}
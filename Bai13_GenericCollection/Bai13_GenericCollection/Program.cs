//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;

namespace Bai13_GenericCollection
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
            {
                Console.WriteLine("Id: " + student.Id + " | Name: " + student.Name);
            }

            Console.WriteLine("\nTong so sinh vien trong list: " + list.Count + " sinh vien");
        }
    }
}
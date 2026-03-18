//Mã sv: 23115053122103
//Tên: Nguyễn Hồ Hòa Bình
using System;
using System.Collections.Generic;
using System.Linq;

namespace Bai18_GenericCollection
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<Student> list = new List<Student>()
            {
                new Student{Name="An",Score=8},
                new Student{Name="Binh",Score=9},
                new Student{Name="Chi",Score=7}
            };

            Console.WriteLine("Danh sách sinh viên:");
            foreach (var student in list)
            {
                Console.WriteLine(student.Name + " " + student.Score);
            }

            var top = list.OrderByDescending(s => s.Score).First();

            Console.Write("\nSinh viên có điểm cao nhất: ");
            Console.WriteLine(top.Name + " " + top.Score);
        }
    }
}
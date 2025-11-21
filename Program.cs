using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTapTuan2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
            {
                new Student(1, "Anh", 17),
                new Student(2, "Binh", 16),
                new Student(3, "Cuong", 17),
                new Student(4, "Chau", 20),
                new Student(5, "Tam", 19),
            };
            //Cau a
            Console.WriteLine("a. Danh sach toan bo hoc sinh:");
            foreach (var s in students)
                s.InThongTin();
            Console.WriteLine();
            
            //Cau b
            Console.WriteLine("b. Hoc sinh co tuoi tu 15 den 18");
            var age15_18 = students.Where(s => s.Age >= 15 && s.Age <= 18);
            foreach (var s in age15_18)
                s.InThongTin();
            Console.WriteLine();

            //Cau c
            Console.WriteLine("c. Hoc sinh co ten bat dau voi chu 'A'");
            var startWithA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            foreach(var s in startWithA)
                s.InThongTin();
            Console.WriteLine();

            //Cau d
            Console.WriteLine("d. Tong tuoi cua tat ca hoc sinh");
            int sumAge = students.Sum(s => s.Age);
            Console.WriteLine("Tong tuoi = " + sumAge);
            Console.WriteLine();

            //Cau e
            Console.WriteLine("e. Hoc sinh co tuoi lon nhat");
            int maxAge = students.Max(s => s.Age);
            var oldest = students.Where(s => s.Age == maxAge);
            foreach (var s in oldest)
                s.InThongTin();
            Console.WriteLine();

            //Cau f
            Console.WriteLine("f. Dsach hoc sinh sau khi sap xep theo tuoi tang dan ");
            var sorted = students.OrderBy(s => s.Age);
            foreach (var s in sorted)
                s.InThongTin();
            Console.WriteLine();
        }
    }
}

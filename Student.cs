using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTapTuan2
{
    internal class Student
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }    
        public Student(int iD, string name, int age)
        {
            this.ID = iD;
            this.Name = name;
            this.Age = age;
        }
        public void InThongTin()
        {
            Console.WriteLine("MaSo HS: {0}, Ten HS: {1}, Tuoi: {2}", this.ID, this.Name, this.Age);
        }

    }
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Linq;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace Lesson_6_LINQ


// LINO - SQL
//IEnumerable IQueryable
// System.Data.Linq
//Linq to Object
// Linq to SQL
// Linq to XML

{
    public class Student
    {
        public int Age { get; set; }
        public string FN { get; set; }
        public string LN { get; set; }
        public string City { get; set; }
        public override string ToString()
        {
            return $"{FN,15} {LN,15} {City,15} {Age,5}";
        }
    }


    internal class Program
    {
        public static void Func_student_create(List<Student> students)
        {
            Random rnd = new Random();
            string[] city = { "c2", "c4", "c5", "c10", "c1", "c123", "c45" };

            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(200);
                students.Add(new Student { FN = "N" + i, LN = "LN" + i, City = city[rnd.Next(0, city.Length - 1)], Age = rnd.Next(16, 20) });
            }
            //foreach (Student student in students)
            //{
            //    Console.WriteLine(student);
            //}
        }


        public static void Find_linq_student(List<Student> students)
        {
            var res = from s in students
                      where s.Age >= 18
                      orderby s.Age
                      select new { s.LN, s.Age };

            foreach (var r in res)
            {
                Console.WriteLine(r);
            }
        }
        static void Main(string[] args)
        {
            List<Student> students = new List<Student> ();
            Func_student_create(students);
            foreach (Student student in students)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine("+++++++++++++'");
            Find_linq_student(students);

        }
    }
}

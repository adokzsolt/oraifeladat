using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace oraifeladat
{
    internal class Program
    {
        public class Student
        {
            

           public string name { get; set; }
          public  string age { get; set; }

            public List<int> grades = new List<int>();

            public Student(string name, string age, List<int> grades)
            {
                this.name = name;
                this.age = age;
                this.grades = grades;
            }

            public double Average()
            {
                double helper = 0;
                foreach (var grade in this.grades)
                {
                    helper += grade;
                }
                return helper / this.grades.Count();
            }

         

        }
       

        static void Main(string[] args)
        {
           List <Student> students = new List<Student>();
            students.Add(new Student("alex", "18", new List<int> {2, 5, 5, 3 }));
            students.Add(new Student("pete", "18", new List<int> {2, 1, 5, 3 }));
            students.Add(new Student("aa", "18", new List<int> {2, 5, 4, 3 }));
            students.Add(new Student("ab", "18", new List<int> {2, 1, 5, 3 }));
            students.Add(new Student("az", "18", new List<int> {2, 5, 2, 3 }));

            foreach (var student in students)
            {
                Console.WriteLine($"{student.name}, {student.age}, {student.Average()}");
            }

        }
    }
}

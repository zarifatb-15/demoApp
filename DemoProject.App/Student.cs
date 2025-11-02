using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject.App
{
    public class Student
    {
      private int _counter;
      public  int Id { get; }
      public  string Name { get; set; }
      public  string Surname {  get; set; }
      public int Age { get; set; }
      public  double Point { get; set; }


        public Student(int counter, int id, string name, string surname, int age, double point)
        {
            _counter = counter;
            Id = id;
            Name = name;
            Surname = surname;
            Age = age;
            Point = point;
        }


        
     public static bool operator >(Student student, Student student1)
        {
            return student>student1 ;
        }
        public static bool operator< (Student student, Student student1)
        {
            return student < student1;
        }

        public  void ShowInfo()
        {
            Console.WriteLine($"ID:{Id}, Name:{Name}, Surname:{Surname}, Age:{Age}, Point:{Point}");
        }
      






    }
}

using System;

namespace VariablesDatatypesConcatenation
{
    class Program
    {
        static void Main(string[] args)
        {
            string name;
            int age;
            double gpa;
            char sex;

            name = "Craig";
            age = 30;
            gpa = 3.5;
            sex = 'M';

            Console.WriteLine("Hi my name is" + name);
            Console.WriteLine("My age is " + age);
            Console.WriteLine("My GPA is " + gpa);
            Console.WriteLine("My sex is " + sex);
        }
    }
}
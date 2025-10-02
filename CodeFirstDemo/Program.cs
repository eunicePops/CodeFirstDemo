using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirstDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new SchoolContext())
            {
                //force EF to create database if it doesnt exist 
                context.Database.Initialize(force: true);

                var student = new Student
                {
                    FirstName = "Praise",
                    LastName = "Alonge",
                    EnrollmentDate = DateTime.Now,
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student Added with ID: " + student.StudentId);
                }

                    Console.WriteLine("Press any key to exit....");
                    Console.ReadKey();


                }
            
        
    }
}

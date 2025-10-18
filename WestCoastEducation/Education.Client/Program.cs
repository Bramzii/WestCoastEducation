using System;
using System.Collections.Generic;
using Education.Domain;

namespace Education.Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var teacher1 = new Teacher
            {
                FirstName = "Michael",
                LastName = "Gustavsson",
                PersonalIdentityNumber = "19900101-1234",
                AreaOfKnowledge = ".NET/C#",
                ResponsibleCourses = "C#/net. Grund"
            };


            var teacher2 = new Teacher
            {
                FirstName = "Dima",
                LastName = "Counterstrike",
                PersonalIdentityNumber = "19801010-4321",
                AreaOfKnowledge = "Databaser",
                ResponsibleCourses = "DB201"
            };

            var student1 = new Student
            {
                FirstName = "Kevin",
                LastName = "Valorant",
                PersonalIdentityNumber = "20000101-0001"
            };

            var student2 = new Student
            {
                FirstName = "Beddi",
                LastName = "Staffanstorp",
                PersonalIdentityNumber = "200304110000"
            };

            var course = new Course
            {
                CourseId = "SQL",
                Title = "Databas",
                CourseLength = "4 veckor",
                StartDate = DateTime.Today.AddDays(7),
                EndDate = DateTime.Today.AddDays(49),
                Type = CourseType.Classroom,
                Student = new List<Student>(),
                Teacher = new List<Teacher>(),
                Administrator = new List<Administrator>(),
                EducationLeader = new List<EducationLeader>()
            };

            course.AddStudent(student1);
            course.AddStudent(student2);
            course.AddTeacher(teacher1);
            course.AddTeacher(teacher2);

            Console.WriteLine("Kurs:");
            Console.WriteLine($"{course.CourseId} - {course.Title}");
            Console.WriteLine($"Längd: {course.CourseLength}");
            Console.WriteLine($"Start: {course.StartDate:yyyy-MM-dd}");
            Console.WriteLine($"Slut: {course.EndDate:yyyy-MM-dd}");
            Console.WriteLine($"Typ: {course.Type}");
            Console.WriteLine();

            Console.WriteLine("Lärare:");
            foreach (var t in course.Teacher)
            {
                Console.WriteLine($"{t.FirstName} {t.LastName} - {t.AreaOfKnowledge}");
            }

            Console.WriteLine();
            Console.WriteLine("Studenter:");
            foreach (var s in course.Student)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName}");
            }

            Console.WriteLine();
            Console.WriteLine("Programmet klart.");
        }
    }
}

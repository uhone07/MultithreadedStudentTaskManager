using System;
using System.Collections.Generic;
using System.Threading;

namespace MultithreadedStudentTaskManager
{
    /// <summary>
    /// Represents a student with a name, number, and a single mark.
    /// </summary>
    class Student
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public int Marks { get; set; }

        public Student(string name, string number, int marks)
        {
            Name = name;
            Number = number;
            Marks = marks;
        }
    }

    class Program
    {
        // Shared list of students accessible by all threads
        static List<Student> students = new List<Student>();

        static void Main(string[] args)
        {
            // 1. Create at least 5 students
            students.Add(new Student("Lefa", "ST001", 75));
            students.Add(new Student("Thabo", "ST002", 82));
            students.Add(new Student("Naledi", "ST003", 60));
            students.Add(new Student("Kgomotso", "ST004", 90));
            students.Add(new Student("Palesa", "ST005", 45));

            // 2. Create three separate threads for the three tasks
            Thread infoThread = new Thread(new ThreadStart(DisplayStudentInfo));
            Thread averageThread = new Thread(new ThreadStart(CalculateAverage));
            Thread reportThread = new Thread(new ThreadStart(GenerateReport));

            // 3. Start all threads
            infoThread.Start();
            averageThread.Start();
            reportThread.Start();

            // 4. Wait for all threads to finish before exiting the application
            infoThread.Join();
            averageThread.Join();
            reportThread.Join();

            Console.WriteLine("All tasks completed.");
            Console.ReadKey(); // Pause the console so you can see the output
        }

        /// <summary>
        /// Task 1: Displays each student's name, number, and marks.
        /// </summary>
        static void DisplayStudentInfo()
        {
            Console.WriteLine("Student Information Thread Started...");
            foreach (var student in students)
            {
                Console.WriteLine($"Student: {student.Name}");
                Console.WriteLine($"Student Number: {student.Number}");
                Console.WriteLine($"Marks: {student.Marks}");
                Console.WriteLine(); // blank line between students
            }
        }

        /// <summary>
        /// Task 2: Calculates and displays the average mark of all students.
        /// </summary>
        static void CalculateAverage()
        {
            Console.WriteLine("Calculating Average Thread Started...");
            if (students.Count == 0) return;

            double total = 0;
            foreach (var student in students)
            {
                total += student.Marks;
            }
            double average = total / students.Count;
            Console.WriteLine($"Average Mark: {average:F1}");
        }

        /// <summary>
        /// Task 3: Generates a report (simple completion message).
        /// </summary>
        static void GenerateReport()
        {
            Console.WriteLine("Report Thread Started...");
            // In a real scenario, this could create a file or a formatted summary.
            Console.WriteLine("Report Generation Complete.");
        }
    }
}

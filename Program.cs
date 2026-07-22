using System;

namespace StudentAdmissionManagement
{
    class Student
    {
        // Private data members
        private int studentId;
        private string studentName;
        private string course;

        // Constructor
        public Student(int id, string name, string courseName)
        {
            studentId = id;
            studentName = name;
            course = courseName;
        }

        // Method to display student details
        public void DisplayDetails()
        {
            Console.WriteLine("\n----- Student Admission Details -----");
            Console.WriteLine("Student ID   : " + studentId);
            Console.WriteLine("Student Name : " + studentName);
            Console.WriteLine("Course       : " + course);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int id;
            string name;
            string course;

            Console.WriteLine("===== Student Admission Management =====");

            Console.Write("Enter Student ID: ");
            id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Student Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Course Name: ");
            course = Console.ReadLine();

            // Object Creation
            Student s1 = new Student(id, name, course);

            // Display student details
            s1.DisplayDetails();

            Console.WriteLine("\nAdmission Successful!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
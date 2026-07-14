using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LAB1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            student.AcceptDetails();
            student.CheckScolarshipEligibility();
            Console.WriteLine("===============================");
            student.DisplayDetails();
        }
    }
    public class Student
    {
        public int AdmissionNumber;
        public string StudentName;
        public string Course;
        public int Semester;
        private double Fees;
        private bool IsScholarshipEligible;
        private const double ScolarshipRate = 0.10;
        public Student() {
            Console.WriteLine("===============================");
            Console.WriteLine("Student object Created");
            Console.WriteLine("===============================");
        }
        public void AcceptDetails() {
            Console.WriteLine("Enter Admission Number: ");
            AdmissionNumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Student Name: ");
            StudentName = Console.ReadLine();
            Console.WriteLine("Enter Course: ");
            Course = Console.ReadLine();
            Console.WriteLine("Enter Semester: ");
            Semester = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Fees: ");
            Fees = Convert.ToDouble(Console.ReadLine());
        }
        public void CheckScolarshipEligibility() {
            if (Fees >= 50000)
            {
                IsScholarshipEligible = true;
            }
            else {
                IsScholarshipEligible = false;
            }
        }
        public void DisplayDetails() { 
            Console.WriteLine("Admission Number: " + AdmissionNumber);
            Console.WriteLine("Student Name: " + StudentName);
            Console.WriteLine("Course: " + Course);
            Console.WriteLine("Semester: " + Semester);
            if (IsScholarshipEligible)
            {
                Console.WriteLine("Scholarship Eligible: Yes");
                Fees = Fees - (Fees * ScolarshipRate);
                Console.WriteLine("Fees: " + Fees);
            }
            else
            {
                Console.WriteLine("Scholarship Eligible: No");
                Console.WriteLine("Fees: " + Fees);
            }
        }
    }
}

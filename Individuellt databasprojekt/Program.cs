using System;
using Individuellt_databasprojekt.Models;
using Individuellt_databasprojekt.EFServices;
using Individuellt_databasprojekt.AdoServices;

namespace Individuellt_databasprojekt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new AlmersContext();

            var teacherDeptService = new TeacherDepartmentService(context);
            var studentService = new StudentService(context);
            var courseService = new CourseService(context);
            var staffAdoService = new AdoStaffService();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Almers Skola ===");
                Console.WriteLine("1. Lärare per avdelning");
                Console.WriteLine("2. Visa alla elever");
                Console.WriteLine("3. Visa aktiva kurser");
                Console.WriteLine("4. Personalöversikt + lägg till personal");
                Console.WriteLine("5. Elevens betyg");
                Console.WriteLine("6. Lön per avdelning");
                Console.WriteLine("7. Medellön per avdelning");
                Console.WriteLine("8. Hämta elevinfo");
                Console.WriteLine("9. Sätt betyg");
                Console.WriteLine("0. Avsluta");
                Console.Write("Val: ");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        teacherDeptService.ShowTeachersPerDepartment();
                        break;
                    case "2":
                        studentService.ShowAllStudents();
                        break;
                    case "3":
                        courseService.ShowActiveCourses();
                        break;
                    case "4":
                        Console.WriteLine("1. Visa personalöversikt");
                        Console.WriteLine("2. Lägg till ny personal");
                        Console.Write("Val: ");
                        var sub = Console.ReadLine();
                        if (sub == "1")
                            staffAdoService.ShowStaffOverview();
                        else if (sub == "2")
                            staffAdoService.AddNewStaff();
                        break;
                    case "5":
                        staffAdoService.ShowStudentGrades();
                        break;
                    case "6":
                        staffAdoService.ShowSalaryPerDepartment();
                        break;
                    case "7":
                        staffAdoService.ShowAverageSalaryPerDepartment();
                        break;
                    case "8":
                        staffAdoService.ShowStudentInfoByStoredProcedure();
                        break;
                    case "9":
                        staffAdoService.SetGradeWithTransaction();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }

                Console.WriteLine("\nTryck valfri tangent för att fortsätta...");
                Console.ReadKey();
            }
        }
    }
}

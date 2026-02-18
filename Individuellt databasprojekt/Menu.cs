using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Individuellt_databasprojekt.EFServices;
using Individuellt_databasprojekt.AdoServices;


namespace Individuellt_databasprojekt
{

    public static class Menu
    {
        //// Tjänster som menyn använder
        //private readonly TeacherDepartmentService _teacherDeptService;
        //private readonly StudentService _studentService;
        //private readonly CourseService _courseService;
        //private readonly AdoStaffService _staffAdoService;

        //public Menu(
        //    TeacherDepartmentService teacherDeptService,
        //    StudentService studentService,
        //    CourseService courseService,
        //    AdoStaffService staffAdoService)
        //{
        //    _teacherDeptService = teacherDeptService;
        //    _studentService = studentService;
        //    _courseService = courseService;
        //    _staffAdoService = staffAdoService;
        //}

        public static void Show()
        {
            string choice ="";

            do
            {
                Console.Clear();

                // Skriver ut menyn
                Console.WriteLine("=== Almers Skola ===");
                Console.WriteLine("1. Lärare per avdelning");
                Console.WriteLine("2. Visa alla elever");
                Console.WriteLine("3. Visa aktiva kurser");
                Console.WriteLine("4. Personalöversikt / Lägg till personal");
                Console.WriteLine("5. Elevens betyg");
                Console.WriteLine("6. Lön per avdelning");
                Console.WriteLine("7. Medellön per avdelning");
                Console.WriteLine("8. Elevinformation");
                Console.WriteLine("9. Sätt ett betyg");
                Console.WriteLine("0. Avsluta");
                Console.Write("Val: ");

                choice = Console.ReadLine();

                // Hanterar användarens val
                switch (choice)
                {
                    case "1":
                        TeacherDepartmentService.ShowTeachersWithDepartments();
                        break;

                    case "2":
                        StudentService.ShowAllStudents();
                        break;

                    case "3":
                        CourseService.ShowActiveCourses();
                        break;

                    case "4":
                        Console.WriteLine("1. Visa personalöversikt");
                        Console.WriteLine("2. Lägg till ny personal");
                        Console.Write("Val: ");
                        var sub = Console.ReadLine();

                        if (sub == "1")
                            AdoStaffService.ShowAllStaff();
                        else if (sub == "2")
                            AdoStaffService.AddNewStaff();
                        break;

                    case "5":
                        AdoStaffService.ShowStudentGrades();
                        break;

                    case "6":
                        AdoStaffService.ShowSalaryPerDepartment();
                        break;

                    case "7":
                        AdoStaffService.ShowAverageSalaryPerDepartment();
                        break;

                    case "8":
                        AdoStaffService.ShowStudentInfoByStoredProcedure();
                        break;

                    case "9":
                        AdoStaffService.SetGradeWithTransaction();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }

                Console.WriteLine("\nTryck valfri tangent för att fortsätta...");
                Console.ReadKey();

            } while (choice != "0");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Individuellt_databasprojekt.Models;
using Microsoft.EntityFrameworkCore;

namespace Individuellt_databasprojekt.EFServices
{
    public class TeacherDepartmentService
    {
        public static void ShowTeachersWithDepartments()
        {
            using (var context = new AlmersContext())
            {
                var teachers = context.Staff
                .Include(s => s.Department) // Hämtar avdelningen
                .Where(s => s.Role.RoleName == "Lärare") // Filtrerar på lärare
                .GroupBy(s => s.Department.DepartmentName) // Grupperar per avdelning
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();

                Console.WriteLine("\n--- Lärare per avdelning ---\n");

                if (!teachers.Any())
                {
                    Console.WriteLine("Inga lärare hittades.");
                    return;
                }

                foreach (var t in teachers)
                {
                    Console.WriteLine($"{t.Department}: {t.Count} lärare");
                }
            }
        }
    }

}

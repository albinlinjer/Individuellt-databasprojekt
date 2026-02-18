using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Individuellt_databasprojekt.Models;
using Microsoft.EntityFrameworkCore;

namespace Individuellt_databasprojekt.EFServices
{
    public class CourseService
    {
        public static void ShowActiveCourses()
        {
            using (var context = new AlmersContext())
            {
                // Hämtar alla aktiva kurser
                var courses = context.Subjects
                    .Where(s => s.IsActive)
                    .ToList();

                Console.WriteLine("\n--- Aktiva kurser ---\n");

                // Skriver ut kursnamnen
                foreach (var c in courses)
                {
                    Console.WriteLine(c.SubjectName);
                }
            }
        }
    }
}



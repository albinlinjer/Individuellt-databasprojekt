using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Individuellt_databasprojekt.Models;
using Microsoft.EntityFrameworkCore;

namespace Individuellt_databasprojekt.EFServices
{

    public class StudentService
    {

        public static void ShowAllStudents()
        {
            using (var context = new AlmersContext())
            {
                var students = context.Students
                    .Include(s => s.Class)
                    .OrderBy(s => s.LastName)
                    .ToList();

                Console.WriteLine("\n--- Alla elever ---\n");

                if (!students.Any())
                {
                    Console.WriteLine("Inga elever hittades.");
                    return;
                }

                foreach (var s in students)
                {
                    Console.WriteLine($"{s.FirstName} {s.LastName} – Klass: {s.Class?.ClassName}");
                }
            }
        }
    }
}



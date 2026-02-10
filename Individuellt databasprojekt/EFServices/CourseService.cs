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
            private readonly AlmersContext _context;

            public CourseService(AlmersContext context)
            {
                _context = context;
            }

            public void ShowActiveCourses()
            {
                var courses = _context.Subjects
                    .Where(s => s.IsActive)
                    .ToList();

                Console.WriteLine("\n--- Aktiva kurser ---\n");

                foreach (var c in courses)
                {
                    Console.WriteLine($"{c.SubjectName}");
                }
            }
        }
}

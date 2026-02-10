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
            private readonly AlmersContext _context;

            public StudentService(AlmersContext context)
            {
                _context = context;
            }

            public void ShowAllStudents()
            {
                var students = _context.Students
                    .Include(s => s.Class)
                    .ToList();

                Console.WriteLine("\n--- Alla elever ---\n");

                foreach (var s in students)
                {
                    Console.WriteLine(
                        $"{s.FirstName} {s.LastName} | Personnummer: {s.PersonalNumber} | Klass: {s.Class.ClassName}"
                    );
                }
            }
        }
}


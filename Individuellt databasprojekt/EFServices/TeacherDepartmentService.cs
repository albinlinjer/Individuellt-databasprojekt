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
        private readonly AlmersContext _context;

        public TeacherDepartmentService(AlmersContext context)
        {
            _context = context;
        }

        public void ShowTeachersPerDepartment()
        {
            var result = _context.Staff
                .Include(s => s.Role)
                .Include(s => s.Department)
                .Where(s => s.Role.RoleName == "Lärare")
                .GroupBy(s => s.Department.DepartmentName)
                .Select(g => new
                {
                    Department = g.Key,
                    Count = g.Count()
                })
                .ToList();

            Console.WriteLine("\n--- Lärare per avdelning ---\n");

            foreach (var item in result)
            {
                Console.WriteLine($"{item.Department}: {item.Count} lärare");
            }
        }
    }

}

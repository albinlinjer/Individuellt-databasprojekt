using System;
using Microsoft.Data.SqlClient;

namespace Individuellt_databasprojekt.AdoServices
{
    public class AdoStaffService
    {
        private readonly string _connectionString =
            "Server=.;Database=Almers;Trusted_Connection=True;TrustServerCertificate=True";

        // Personalöversikt
        public void ShowStaffOverview()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                SELECT 
                    s.FirstName,
                    s.LastName,
                    r.RoleName,
                    d.DepartmentName,
                    DATEDIFF(YEAR, s.HireDate, GETDATE()) AS YearsWorked
                FROM Staff s
                JOIN Role r ON s.RoleID = r.RoleID
                JOIN Department d ON s.DepartmentID = d.DepartmentID;
            ";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            Console.WriteLine("\n--- Personalöversikt ---\n");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["FirstName"]} {reader["LastName"]} | " +
                    $"{reader["RoleName"]} | " +
                    $"{reader["DepartmentName"]} | " +
                    $"{reader["YearsWorked"]} år"
                );
            }
        }

        // Lägg till ny personal
        public void AddNewStaff()
        {
            Console.Write("Förnamn: ");
            string? first = Console.ReadLine();

            Console.Write("Efternamn: ");
            string? last = Console.ReadLine();

            Console.Write("Personnummer: ");
            string? pnr = Console.ReadLine();

            Console.Write("RollID: ");
            int roleId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("AvdelningID: ");
            int depId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Lön: ");
            int salary = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Anställningsdatum (YYYY-MM-DD): ");
            string? hireDate = Console.ReadLine();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string insert = @"
                INSERT INTO Staff (FirstName, LastName, PersonalNumber, RoleID, DepartmentID, Salary, HireDate)
                VALUES (@FirstName, @LastName, @PNR, @RoleID, @DepID, @Salary, @HireDate);
            ";

            using var cmd = new SqlCommand(insert, conn);

            cmd.Parameters.AddWithValue("@FirstName", first ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@LastName", last ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@PNR", pnr ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@RoleID", roleId);
            cmd.Parameters.AddWithValue("@DepID", depId);
            cmd.Parameters.AddWithValue("@Salary", salary);
            cmd.Parameters.AddWithValue("@HireDate", hireDate ?? (object)DBNull.Value);

            cmd.ExecuteNonQuery();

            Console.WriteLine("\nNy personal sparad!");
        }

        // Alla betyg för en elev
        public void ShowStudentGrades()
        {
            Console.Write("Ange elevens Id: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                SELECT 
                    st.FirstName,
                    st.LastName,
                    sub.SubjectName,
                    g.GradeValue,
                    g.GradeDate,
                    t.FirstName AS TeacherFirstName,
                    t.LastName AS TeacherLastName
                FROM Grade g
                JOIN Student st ON g.StudentID = st.StudentID
                JOIN Subject sub ON g.SubjectID = sub.SubjectID
                JOIN Staff t ON g.TeacherID = t.StaffID
                WHERE st.StudentID = @StudentID;
            ";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@StudentID", studentId);

            using var reader = cmd.ExecuteReader();

            Console.WriteLine("\n--- Elevens betyg ---\n");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["FirstName"]} {reader["LastName"]} | " +
                    $"{reader["SubjectName"]} | Betyg: {reader["GradeValue"]} | " +
                    $"Lärare: {reader["TeacherFirstName"]} {reader["TeacherLastName"]} | " +
                    $"Datum: {((DateTime)reader["GradeDate"]).ToShortDateString()}"
                );
            }
        }

        // Lön per avdelning
        public void ShowSalaryPerDepartment()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                SELECT 
                    d.DepartmentName,
                    SUM(s.Salary) AS TotalSalary
                FROM Staff s
                JOIN Department d ON s.DepartmentID = d.DepartmentID
                GROUP BY d.DepartmentName;
            ";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            Console.WriteLine("\n--- Lön per avdelning ---\n");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["DepartmentName"]}: {reader["TotalSalary"]} kr / månad"
                );
            }
        }

        // Medellön per avdelning
        public void ShowAverageSalaryPerDepartment()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            string query = @"
                SELECT 
                    d.DepartmentName,
                    AVG(CAST(s.Salary AS DECIMAL(18,2))) AS AvgSalary
                FROM Staff s
                JOIN Department d ON s.DepartmentID = d.DepartmentID
                GROUP BY d.DepartmentName;
            ";

            using var cmd = new SqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            Console.WriteLine("\n--- Medellön per avdelning ---\n");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["DepartmentName"]}: {reader["AvgSalary"]} kr"
                );
            }
        }

        // Stored Procedure: elevinfo
        public void ShowStudentInfoByStoredProcedure()
        {
            Console.Write("Ange elevens Id: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var cmd = new SqlCommand("GetStudentInfo", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@StudentID", studentId);

            using var reader = cmd.ExecuteReader();

            Console.WriteLine("\n--- Elevinfo (Stored Procedure) ---\n");

            while (reader.Read())
            {
                Console.WriteLine(
                    $"Namn: {reader["FirstName"]} {reader["LastName"]} | " +
                    $"Personnummer: {reader["PersonalNumber"]} | " +
                    $"Klass: {reader["ClassName"]}"
                );
            }
        }

        // Sätt betyg med Transaction
        public void SetGradeWithTransaction()
        {
            Console.Write("ElevID: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("ÄmnesID: ");
            int subjectId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("LärarID: ");
            int teacherId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("Betyg (t.ex A-F): ");
            string? gradeValue = Console.ReadLine();

            using var conn = new SqlConnection(_connectionString);
            conn.Open();

            using var transaction = conn.BeginTransaction();

            try
            {
                string insert = @"
                    INSERT INTO Grade (StudentID, SubjectID, TeacherID, GradeValue, GradeDate)
                    VALUES (@StudentID, @SubjectID, @TeacherID, @GradeValue, GETDATE());
                ";

                using var cmd = new SqlCommand(insert, conn, transaction);

                cmd.Parameters.AddWithValue("@StudentID", studentId);
                cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                cmd.Parameters.AddWithValue("@TeacherID", teacherId);
                cmd.Parameters.AddWithValue("@GradeValue", gradeValue ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();

                transaction.Commit();
                Console.WriteLine("\nBetyg sparat med transaction!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel inträffade: {ex.Message}");
                transaction.Rollback();
                Console.WriteLine("Transaction rullades tillbaka.");
            }
        }
    }
}

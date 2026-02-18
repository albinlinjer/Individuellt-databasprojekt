using Individuellt_databasprojekt.Models;
using Microsoft.Data.SqlClient;
using System;

namespace Individuellt_databasprojekt.AdoServices
{
    public class AdoStaffService
    {
        // Anslutningssträng till SQL Server
        private static readonly string _connectionString =
            "Server=.;Database=Almers;Trusted_Connection=True;TrustServerCertificate=True";

        //Visar personalöversikt
        //public static void ShowStaffOverview()
        //{
        //    using (var conn = new SqlConnection(_connectionString))
        //    {

        //        conn.Open();

        //        // Enkel SQL-fråga som hämtar personal + roll + avdelning
        //        string query = @"
        //        SELECT 
        //            s.FirstName,
        //            s.LastName,
        //            r.RoleName,
        //            d.DepartmentName
        //        FROM Staff s
        //        JOIN Role r ON s.RoleID = r.RoleID
        //        JOIN Department d ON s.DepartmentID = d.DepartmentID;
        //    ";

        //        using var cmd = new SqlCommand(query, conn);
        //        using var reader = cmd.ExecuteReader();

        //        Console.WriteLine("\n--- Personalöversikt ---\n");

        //        // Skriver ut varje rad från databasen
        //        while (reader.Read())
        //        {
        //            Console.WriteLine(
        //                $"{reader["FirstName"]} {reader["LastName"]} | " +
        //                $"{reader["RoleName"]} | " +
        //                $"{reader["DepartmentName"]}"
        //            );
        //        }
        //    }

        //}

        public static void ShowAllStaff()
        {


            Console.WriteLine("\n--- Personalöversikt ---\n");
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var query = @"
                SELECT 
                        s.FirstName, 
                        s.LastName, 
                        d.DepartmentName, 
                        r.RoleName 
                    FROM Staff s 
                    JOIN Department d ON s.DepartmentID = d.DepartmentID 
                    JOIN Role r ON s.RoleID = r.RoleID 
                    ORDER BY s.LastName; 
                ";

                using (var command = new SqlCommand(query, conn))
                {

                    using (var reader = command.ExecuteReader())
                    {
                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Ingen personal hittades.");
                            return;
                        }

                        while (reader.Read())
                        {
                            Console.WriteLine($"{reader["FirstName"]} {reader["LastName"]} – {reader["RoleName"]} ({reader["DepartmentName"]})");
                        }
                    }
                }
            }
        }

        // Lägger till ny personal
        public static void AddNewStaff()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                Console.WriteLine("\n--- Lägg till ny personal ---\n");

                // Tar in enkel input från användaren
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

                conn.Open();

                // Enkel INSERT-sats
                string insert = @"
                INSERT INTO Staff (FirstName, LastName, PersonalNumber, RoleID, DepartmentID)
                VALUES (@FirstName, @LastName, @PNR, @RoleID, @DepID);
                ";

                using var cmd = new SqlCommand(insert, conn);

                // Skickar in parametrar till SQL
                cmd.Parameters.AddWithValue("@FirstName", first ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@LastName", last ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@PNR", pnr ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@RoleID", roleId);
                cmd.Parameters.AddWithValue("@DepID", depId);

                cmd.ExecuteNonQuery();

                Console.WriteLine("\nNy personal sparad!");
            }
        }

        // Visar alla betyg för en elev
        public static void ShowStudentGrades()
        {
            Console.Write("Ange elevens Id: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Enkel SELECT med JOINs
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

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@StudentID", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Elevens betyg ---\n");

                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Inget betyg hittades för denna elev."); return;
                        }

                        // Skriver ut varje betyg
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
                }
            }
        }

        // Lön per avdelning
        public static void ShowSalaryPerDepartment()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"
                SELECT 
                   d.DepartmentName,
                   SUM(s.Salary) AS TotalSalary
                   FROM Staff s
                   JOIN Department d ON s.DepartmentID = d.DepartmentID
                   GROUP BY d.DepartmentName;
                ";

                using (var cmd = new SqlCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {


                        Console.WriteLine("\n--- Lön per avdelning ---\n");

                        while (reader.Read())
                        {
                            Console.WriteLine(
                                $"{reader["DepartmentName"]}: {reader["TotalSalary"]} kr / månad"
                            );
                        }
                    }
                }
            }
        }

        // Medellön per avdelning
        public static void ShowAverageSalaryPerDepartment()
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                string query = @"
                SELECT 
                    d.DepartmentName,
                    AVG(CAST(s.Salary AS DECIMAL(18,2))) AS AvgSalary
                    FROM Staff s
                    JOIN Department d ON s.DepartmentID = d.DepartmentID
                    GROUP BY d.DepartmentName;
                ";

                using (var cmd = new SqlCommand(query, conn))
                {

                    using (var reader = cmd.ExecuteReader())
                    {

                        Console.WriteLine("\n--- Medellön per avdelning ---\n");

                        while (reader.Read())
                        {
                            string department = reader["DepartmentName"].ToString()!;
                            decimal avgSalary = Convert.ToDecimal(reader["AvgSalary"]);
                            Console.WriteLine($"{"DepartmentName"}: {avgSalary.ToString("F2")} kr");
                        }
                    }
                }
            }
        }

        // Sätter betyg
        public static void SetGradeWithTransaction()
        {
            Console.Write("ElevID: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("ÄmnesID: ");
            int subjectId = int.Parse(Console.ReadLine() ?? "0");

            Console.Write("LärarID: ");
            int teacherId = int.Parse(Console.ReadLine() ?? "0");

            string? gradeValue;

            while (true)
            {
                Console.Write("Betyg (A-F): ");
                gradeValue = Console.ReadLine()?.ToUpper();

                if (gradeValue is "A" or "B" or "C" or "D" or "E" or "F")
                    break;

                Console.WriteLine("Ogiltigt val, försök igen.\n");
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string insert = @"
                                INSERT INTO Grade (StudentID, SubjectID, TeacherID, GradeValue, GradeDate)
                                VALUES (@StudentID, @SubjectID, @TeacherID, @GradeValue, GETDATE());
                            ";

                        using (var cmd = new SqlCommand(insert, conn, transaction))
                        {


                            cmd.Parameters.AddWithValue("@StudentID", studentId);
                            cmd.Parameters.AddWithValue("@SubjectID", subjectId);
                            cmd.Parameters.AddWithValue("@TeacherID", teacherId);
                            cmd.Parameters.AddWithValue("@GradeValue", gradeValue);

                            cmd.ExecuteNonQuery();

                            transaction.Commit();
                            Console.WriteLine("\nBetyg sparat!");
                        }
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

        // Visar elevinformation
        public static void ShowStudentInfoByStoredProcedure()
        {

            Console.Write("Ange elevens Id: ");
            int studentId = int.Parse(Console.ReadLine() ?? "0");

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (var cmd = new SqlCommand("GetStudentInfo", conn))
                {

                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", studentId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Elevinfo ---\n");

                        if (!reader.HasRows)
                        {
                            Console.WriteLine("Ingen elev hittades med detta ID.");
                            return;
                        }

                        while (reader.Read())
                        {
                            Console.WriteLine(
                                $"Namn: {reader["FirstName"]} {reader["LastName"]} | " +
                                $"Personnummer: {reader["PersonalNumber"]} | " +
                                $"Klass: {reader["ClassName"]}"
                            );
                        }
                    }
                }
            }
        }
    }
}
using System;
using Microsoft.Data.SqlClient;

namespace LearningManagementSystem
{
    public static class StudentMenu
    {
        public static void ShowMenu(UserInfo user)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine($"    STUDENT PANEL - {user.Name}");
                Console.WriteLine("====================================");
                Console.WriteLine();
                Console.WriteLine("1. View Available Courses");
                Console.WriteLine("2. Enroll in Course");
                Console.WriteLine("3. View My Enrolled Courses");
                Console.WriteLine("4. Logout");
                Console.WriteLine();
                Console.Write("Select an option (1-4): ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        ViewAvailableCourses();
                        break;
                    case "2":
                        EnrollInCourse(user.UserID);
                        break;
                    case "3":
                        ViewEnrolledCourses(user.UserID);
                        break;
                    case "4":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
        
        static void ViewAvailableCourses()
        {
            Console.Clear();
            Console.WriteLine("=== AVAILABLE COURSES ===\n");
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                string query = @"SELECT c.CourseID, c.CourseName, c.Description, u.Name as CreatedBy 
                               FROM Courses c 
                               JOIN Users u ON c.CreatedBy = u.UserID
                               ORDER BY c.CourseName";
                
                using var cmd = new SqlCommand(query, conn);
                using var reader = cmd.ExecuteReader();
                
                if (reader.HasRows)
                {
                    Console.WriteLine($"{"ID",-5} {"Course Name",-25} {"Description",-30} {"Created By",-15}");
                    Console.WriteLine(new string('-', 75));
                    
                    while (reader.Read())
                    {
                        var desc = reader["Description"]?.ToString() ?? "";
                        Console.WriteLine($"{reader["CourseID"],-5} {reader["CourseName"],-25} " +
                                        $"{desc.Substring(0, Math.Min(30, desc.Length)),-30} {reader["CreatedBy"],-15}");
                    }
                }
                else
                {
                    Console.WriteLine("No courses available.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading courses: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        
        static void EnrollInCourse(int studentId)
        {
            Console.Clear();
            Console.WriteLine("=== ENROLL IN COURSE ===\n");
            
            ViewAvailableCourses();
            
            Console.Write("Enter Course ID to enroll: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("Invalid Course ID!");
                Console.ReadKey();
                return;
            }
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                
                // Check if already enrolled
                using var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Enrollments WHERE StudentID = @studentId AND CourseID = @courseId", conn);
                checkCmd.Parameters.AddWithValue("@studentId", studentId);
                checkCmd.Parameters.AddWithValue("@courseId", courseId);
                
                if ((int)checkCmd.ExecuteScalar() > 0)
                {
                    Console.WriteLine("You are already enrolled in this course!");
                    Console.ReadKey();
                    return;
                }
                
                // Enroll student
                using var enrollCmd = new SqlCommand("INSERT INTO Enrollments (StudentID, CourseID) VALUES (@studentId, @courseId)", conn);
                enrollCmd.Parameters.AddWithValue("@studentId", studentId);
                enrollCmd.Parameters.AddWithValue("@courseId", courseId);
                
                Console.WriteLine(enrollCmd.ExecuteNonQuery() > 0 ? "Successfully enrolled in course!" : "Failed to enroll in course.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error enrolling in course: {ex.Message}");
            }
            
            Console.ReadKey();
        }
        
        static void ViewEnrolledCourses(int studentId)
        {
            Console.Clear();
            Console.WriteLine("=== MY ENROLLED COURSES ===\n");
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                string query = @"SELECT c.CourseName, c.Description, e.EnrollmentDate
                               FROM Enrollments e
                               JOIN Courses c ON e.CourseID = c.CourseID
                               WHERE e.StudentID = @studentId
                               ORDER BY e.EnrollmentDate DESC";
                
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@studentId", studentId);
                using var reader = cmd.ExecuteReader();
                
                if (reader.HasRows)
                {
                    Console.WriteLine($"{"Course Name",-25} {"Description",-35} {"Enrollment Date"}");
                    Console.WriteLine(new string('-', 75));
                    
                    while (reader.Read())
                    {
                        var desc = reader["Description"]?.ToString() ?? "";
                        var date = reader["EnrollmentDate"] is DateTime dt ? dt.ToString("MM/dd/yyyy") : "";
                        Console.WriteLine($"{reader["CourseName"],-25} " +
                                        $"{desc.Substring(0, Math.Min(35, desc.Length)),-35} {date}");
                    }
                }
                else
                {
                    Console.WriteLine("No enrolled courses found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading enrolled courses: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
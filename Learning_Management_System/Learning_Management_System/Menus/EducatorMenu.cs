using System;
using Microsoft.Data.SqlClient;

namespace LearningManagementSystem
{
    public static class EducatorMenu
    {
        public static void ShowMenu(UserInfo user)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine($"    EDUCATOR PANEL - {user.Name}");
                Console.WriteLine("====================================");
                Console.WriteLine();
                Console.WriteLine("1. Create New Course");
                Console.WriteLine("2. View My Courses");
                Console.WriteLine("3. View Students in My Courses");
                Console.WriteLine("4. Logout");
                Console.WriteLine();
                Console.Write("Select an option (1-4): ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        CreateCourse(user.UserID);
                        break;
                    case "2":
                        ViewMyCourses(user.UserID);
                        break;
                    case "3":
                        ViewStudentsInCourses(user.UserID);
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
        
        static void CreateCourse(int educatorId)
        {
            Console.Clear();
            Console.WriteLine("=== CREATE NEW COURSE ===\n");
            
            Console.Write("Enter Course Name: ");
            string courseName = Console.ReadLine() ?? "";
            
            if (string.IsNullOrEmpty(courseName))
            {
                Console.WriteLine("Course name cannot be empty!");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Enter Course Description: ");
            string description = Console.ReadLine() ?? "";
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                using var cmd = new SqlCommand("INSERT INTO Courses (CourseName, Description, CreatedBy) VALUES (@courseName, @description, @createdBy)", conn);
                cmd.Parameters.AddWithValue("@courseName", courseName);
                cmd.Parameters.AddWithValue("@description", description ?? "");
                cmd.Parameters.AddWithValue("@createdBy", educatorId);
                
                Console.WriteLine(cmd.ExecuteNonQuery() > 0 ? "\nCourse created successfully!" : "Failed to create course.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating course: {ex.Message}");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        static void ViewMyCourses(int educatorId)
        {
            Console.Clear();
            Console.WriteLine("=== MY COURSES ===\n");
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                string query = @"SELECT CourseID, CourseName, Description,
                               (SELECT COUNT(*) FROM Enrollments WHERE CourseID = c.CourseID) as EnrolledStudents
                               FROM Courses c 
                               WHERE CreatedBy = @educatorId
                               ORDER BY CourseName";
                
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@educatorId", educatorId);
                using var reader = cmd.ExecuteReader();
                
                if (reader.HasRows)
                {
                    Console.WriteLine($"{"ID",-5} {"Course Name",-25} {"Description",-35} {"Students"}");
                    Console.WriteLine(new string('-', 80));
                    
                    while (reader.Read())
                    {
                        var desc = reader["Description"]?.ToString() ?? "";
                        Console.WriteLine($"{reader["CourseID"],-5} {reader["CourseName"],-25} " +
                                        $"{desc.Substring(0, Math.Min(35, desc.Length)),-35} {reader["EnrolledStudents"]}");
                    }
                }
                else
                {
                    Console.WriteLine("No courses found. Create your first course!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading courses: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        
        static void ViewStudentsInCourses(int educatorId)
        {
            Console.Clear();
            Console.WriteLine("=== STUDENTS IN MY COURSES ===\n");
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                string query = @"SELECT c.CourseName, u.Name as StudentName, u.Username, e.EnrollmentDate
                               FROM Enrollments e
                               JOIN Courses c ON e.CourseID = c.CourseID
                               JOIN Users u ON e.StudentID = u.UserID
                               WHERE c.CreatedBy = @educatorId
                               ORDER BY c.CourseName, u.Name";
                
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@educatorId", educatorId);
                using var reader = cmd.ExecuteReader();
                
                if (reader.HasRows)
                {
                    Console.WriteLine($"{"Course Name",-25} {"Student Name",-20} {"Username",-15} {"Enrolled Date"}");
                    Console.WriteLine(new string('-', 80));
                    
                    while (reader.Read())
                    {
                        var date = reader["EnrollmentDate"] is DateTime dt ? dt.ToString("MM/dd/yyyy") : "";
                        Console.WriteLine($"{reader["CourseName"],-25} {reader["StudentName"],-20} " +
                                        $"{reader["Username"],-15} {date}");
                    }
                }
                else
                {
                    Console.WriteLine("No students enrolled in your courses yet.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading student enrollments: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
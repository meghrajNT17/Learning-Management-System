using System;
using Microsoft.Data.SqlClient;

namespace LearningManagementSystem
{
    class Program
    {
        // Connection string - Update this with your SQL Server details
        public static string connectionString = @"Data Source=YISC1102525LT\SQLEXPRESS;
                            Initial Catalog=LearningManagingSystem;
                            Integrated Security=True;
                            Trusted_Connection=True;
                            TrustServerCertificate=True";
        
        static void Main(string[] args)
        {
            Console.Title = "Learning Management System";
            
            try
            {
                // Test database connection on startup
                using var conn = new SqlConnection(connectionString);
                conn.Open();
                Console.WriteLine("Database connection successful!\nPress any key to continue...");
                Console.ReadKey();
                
                // Main application loop
                while (true)
                {
                    Console.Clear();
                    ShowMainMenu();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}");
                Console.WriteLine("Please check your connection string and database setup.");
                Console.ReadKey();
            }
        }
        
        static void ShowMainMenu()
        {
            Console.WriteLine("====================================");
            Console.WriteLine("    LEARNING MANAGEMENT SYSTEM     ");
            Console.WriteLine("====================================\n");
            Console.Write("Enter your username: ");
            string username = Console.ReadLine() ?? "";

            if (string.IsNullOrEmpty(username))
            {
                Console.WriteLine("Username cannot be empty. Press any key to try again...");
                Console.ReadKey();
                return;
            }

            // Get user details from database
            var userInfo = GetUserInfo(username);

            if (userInfo == null)
            {
                Console.WriteLine($"User '{username}' not found!\nPress any key to try again...");
                Console.ReadKey();
                return;
            }

            // Show appropriate menu based on user type
            switch (userInfo.UserType?.ToUpper())
            {
                case "STUDENT":
                    StudentMenu.ShowMenu(userInfo);
                    break;
                case "EDUCATOR":
                    EducatorMenu.ShowMenu(userInfo);
                    break;
                case "MANAGER":
                    ManagerMenu.ShowMenu(userInfo);
                    break;
                default:
                    Console.WriteLine("Invalid user type!");
                    Console.ReadKey();
                    break;
            }
        }
        
        public static UserInfo? GetUserInfo(string username)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();
                using var cmd = new SqlCommand("SELECT UserID, Username, UserType, Name FROM Users WHERE Username = @username", conn);
                cmd.Parameters.AddWithValue("@username", username ?? "");
                using var reader = cmd.ExecuteReader();
                
                return reader.Read() ? new UserInfo
                {
                    UserID = reader["UserID"] is int id ? id : 0,
                    Username = reader["Username"]?.ToString() ?? "",
                    UserType = reader["UserType"]?.ToString() ?? "",
                    Name = reader["Name"]?.ToString() ?? ""
                } : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting user info: {ex.Message}");
                return null;
            }
        }
    }
    
    // User information class
    public class UserInfo
    {
        public int UserID { get; set; }
        public string? Username { get; set; }
        public string? UserType { get; set; }
        public string? Name { get; set; }
    }
}
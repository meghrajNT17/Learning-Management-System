using System;
using Microsoft.Data.SqlClient;

namespace LearningManagementSystem
{
    public static class ManagerMenu
    {
        public static void ShowMenu(UserInfo user)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine($"    MANAGER PANEL - {user.Name}");
                Console.WriteLine("====================================");
                Console.WriteLine();
                Console.WriteLine("1. Add New User");
                Console.WriteLine("2. View All Users");
                Console.WriteLine("3. Delete User");
                Console.WriteLine("4. Logout");
                Console.WriteLine();
                Console.Write("Select an option (1-4): ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        AddNewUser();
                        break;
                    case "2":
                        ViewAllUsers();
                        break;
                    case "3":
                        DeleteUser();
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
        
        static void AddNewUser()
        {
            Console.Clear();
            Console.WriteLine("=== ADD NEW USER ===\n");
            
            Console.Write("Enter Username: ");
            string username = Console.ReadLine() ?? "";
            
            if (string.IsNullOrEmpty(username))
            {
                Console.WriteLine("Username cannot be empty!");
                Console.ReadKey();
                return;
            }
            
            Console.Write("Enter Full Name: ");
            string name = Console.ReadLine() ?? "";
            
            if (string.IsNullOrEmpty(name))
            {
                Console.WriteLine("Name cannot be empty!");
                Console.ReadKey();
                return;
            }
            
            Console.WriteLine("\nSelect User Type:");
            Console.WriteLine("1. Student\n2. Educator\n3. Manager");
            Console.Write("Enter choice (1-3): ");
            
            string userType = Console.ReadLine() switch
            {
                "1" => "Student",
                "2" => "Educator", 
                "3" => "Manager",
                _ => null
            };
            
            if (userType == null)
            {
                Console.WriteLine("Invalid choice!");
                Console.ReadKey();
                return;
            }
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                
                // Check if username exists
                using var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @username", conn);
                checkCmd.Parameters.AddWithValue("@username", username);
                
                if ((int)checkCmd.ExecuteScalar() > 0)
                {
                    Console.WriteLine("Username already exists!");
                    Console.ReadKey();
                    return;
                }
                
                // Add new user
                using var cmd = new SqlCommand("INSERT INTO Users (Username, UserType, Name) VALUES (@username, @userType, @name)", conn);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@userType", userType);
                cmd.Parameters.AddWithValue("@name", name);
                
                Console.WriteLine(cmd.ExecuteNonQuery() > 0 ? 
                    $"\nUser '{username}' added successfully as {userType}!" : 
                    "Failed to add user.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding user: {ex.Message}");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        
        static void ViewAllUsers()
        {
            Console.Clear();
            Console.WriteLine("=== ALL USERS ===\n");
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                using var cmd = new SqlCommand("SELECT UserID, Username, UserType, Name FROM Users ORDER BY UserType, Name", conn);
                using var reader = cmd.ExecuteReader();
                
                if (reader.HasRows)
                {
                    Console.WriteLine($"{"ID",-5} {"Username",-15} {"Type",-10} {"Name"}");
                    Console.WriteLine(new string('-', 60));
                    
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["UserID"],-5} {reader["Username"],-15} " +
                                        $"{reader["UserType"],-10} {reader["Name"]}");
                    }
                }
                else
                {
                    Console.WriteLine("No users found.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading users: {ex.Message}");
            }
            
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        
        static void DeleteUser()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE USER ===\n");
            
            ViewAllUsers();
            
            Console.Write("Enter User ID to delete: ");
            if (!int.TryParse(Console.ReadLine(), out int userId))
            {
                Console.WriteLine("Invalid User ID!");
                Console.ReadKey();
                return;
            }
            
            try
            {
                using var conn = new SqlConnection(Program.connectionString);
                conn.Open();
                
                // Get user details
                using var getUserCmd = new SqlCommand("SELECT Username, Name, UserType FROM Users WHERE UserID = @userId", conn);
                getUserCmd.Parameters.AddWithValue("@userId", userId);
                using var reader = getUserCmd.ExecuteReader();
                
                if (!reader.Read())
                {
                    Console.WriteLine("User not found!");
                    Console.ReadKey();
                    return;
                }
                
                string username = reader["Username"]?.ToString() ?? "";
                string userType = reader["UserType"]?.ToString() ?? "";
                string name = reader["Name"]?.ToString() ?? "";
                reader.Close();
                
                Console.WriteLine($"Are you sure you want to delete user '{username}' ({name}) - {userType}? (y/n): ");
                if (Console.ReadLine()?.ToLower() != "y")
                {
                    Console.WriteLine("Delete cancelled.");
                    Console.ReadKey();
                    return;
                }
                
                // Delete related data first (foreign key constraints)
                string[] deleteQueries = {
                    "DELETE FROM Enrollments WHERE StudentID = @userId",
                    "DELETE FROM TestResults WHERE StudentID = @userId", 
                    "DELETE FROM Tests WHERE CourseID IN (SELECT CourseID FROM Courses WHERE CreatedBy = @userId)",
                    "DELETE FROM Courses WHERE CreatedBy = @userId",
                    "DELETE FROM Users WHERE UserID = @userId"
                };
                
                foreach (string query in deleteQueries)
                {
                    using var deleteCmd = new SqlCommand(query, conn);
                    deleteCmd.Parameters.AddWithValue("@userId", userId);
                    deleteCmd.ExecuteNonQuery();
                }
                
                Console.WriteLine("User deleted successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
            }
            
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}

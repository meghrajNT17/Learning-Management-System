# Learning Management System - Console Application

A comprehensive console-based Learning Management System built with .NET 8 and SQL Server, featuring role-based access control and course management capabilities.

## Features

### 🎓 Student Features
- View available courses
- Enroll in courses
- View enrolled courses with enrollment dates

### 👨‍🏫 Educator Features
- Create new courses
- View created courses with enrollment statistics
- View students enrolled in their courses

### 👨‍💼 Manager Features
- Add new users (Students, Educators, Managers)
- View all system users
- Delete users with cascade operations

## Technology Stack

- **.NET 8.0** - Console Application
- **Microsoft SQL Server** - Database
- **Microsoft.Data.SqlClient** - Database connectivity
- **C#** - Programming language

## Prerequisites

- .NET 8.0 SDK
- SQL Server (Express or full version)
- Visual Studio 2022 or VS Code

## Database Setup

1. Create a SQL Server database named `LearningManagingSystem`
2. Create the following tables:

```sql
-- Users table
CREATE TABLE Users (
    UserID int IDENTITY(1,1) PRIMARY KEY,
    Username nvarchar(50) UNIQUE NOT NULL,
    UserType nvarchar(20) NOT NULL,
    Name nvarchar(100) NOT NULL
);

-- Courses table
CREATE TABLE Courses (
    CourseID int IDENTITY(1,1) PRIMARY KEY,
    CourseName nvarchar(100) NOT NULL,
    Description nvarchar(500),
    CreatedBy int FOREIGN KEY REFERENCES Users(UserID)
);

-- Enrollments table
CREATE TABLE Enrollments (
    EnrollmentID int IDENTITY(1,1) PRIMARY KEY,
    StudentID int FOREIGN KEY REFERENCES Users(UserID),
    CourseID int FOREIGN KEY REFERENCES Courses(CourseID),
    EnrollmentDate datetime DEFAULT GETDATE()
);
```

## Installation & Setup

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/learning-management-system-console.git
   cd learning-management-system-console
   ```

2. **Update connection string**
   - Open `Program.cs`
   - Update the `connectionString` variable with your SQL Server details:
   ```csharp
   public static string connectionString = @"Data Source=YOUR_SERVER;
                                           Initial Catalog=LearningManagingSystem;
                                           Integrated Security=True;
                                           Trusted_Connection=True;
                                           TrustServerCertificate=True";
   ```

3. **Restore packages and build**
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```

## Usage

1. **First Run**: The application will test the database connection on startup
2. **Login**: Enter a username that exists in the Users table
3. **Role-based Access**: The system will display the appropriate menu based on user type

### Sample Users
Insert sample users into your database:
```sql
INSERT INTO Users (Username, UserType, Name) VALUES 
('admin', 'Manager', 'System Administrator'),
('teacher1', 'Educator', 'John Smith'),
('student1', 'Student', 'Jane Doe');
```

## Project Structure

```
Learning_Management_System/
├── Learning_Management_System/
│   ├── Menus/
│   │   ├── StudentMenu.cs      # Student functionality
│   │   ├── EducatorMenu.cs     # Educator functionality
│   │   └── ManagerMenu.cs      # Manager functionality
│   ├── Program.cs              # Main application entry point
│   └── Learning_Management_System.csproj
├── .gitignore
└── README.md
```

## Key Classes

- **Program.cs**: Main application logic and database connection
- **UserInfo**: User data model
- **StudentMenu**: Student-specific operations
- **EducatorMenu**: Educator-specific operations  
- **ManagerMenu**: Manager-specific operations

## Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/new-feature`)
3. Commit your changes (`git commit -am 'Add new feature'`)
4. Push to the branch (`git push origin feature/new-feature`)
5. Create a Pull Request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Future Enhancements

- [ ] Add authentication/password system
- [ ] Implement course materials and assignments
- [ ] Add grading system
- [ ] Create web-based interface
- [ ] Add reporting features
- [ ] Implement course scheduling

## Support

For support or questions, please open an issue in the GitHub repository.
------------------------------------------------------------
Employee Management System (EMS) – ASP.NET Core MVC
------------------------------------------------------------

PROJECT OVERVIEW

This is an Employee Management System (EMS) developed using ASP.NET Core MVC with role-based authentication and authorization.

The system allows managing employees based on user roles such as SuperAdmin, Admin, and User.


------------------------------------------------------------
MULTI-PROJECT SETUP
------------------------------------------------------------

This solution contains multiple projects.

To run both projects simultaneously:

1. Right-click on the Solution
2. Click "Set Startup Projects"
3. Select "Multiple startup projects"
4. Set both projects to "Start"
5. Click Apply → OK
6. Run the solution

Both projects will start together.


------------------------------------------------------------
DATABASE CONFIGURATION
------------------------------------------------------------

Update the Connection String in:

appsettings.json

Add your SQL Server connection string:

"ConnectionStrings": {
  "DefaultConnection": "Your_Connection_String_Here"
}

Automatic Database Initialization:

When you run the project:
- Database will be created automatically (if not exists)
- Required tables will be generated
- One dummy/default user will be inserted automatically


------------------------------------------------------------
ROLE-BASED ACCESS CONTROL
------------------------------------------------------------

SuperAdmin:
- Can view all employees
- Can add employees
- Can edit any employee
- Can delete any employee

Admin:
- Can view all employees
- Can add employees
- Can edit employees
- Can delete employees

Normal User:
- Can view employee list
- Can edit only their own profile
- Cannot add or delete employees

Buttons (Add / Edit / Delete) appear dynamically based on user role.


------------------------------------------------------------
LOGIN INFORMATION
------------------------------------------------------------

- Employee Code must be unique
- Employee Code is used as the Username for login
- Duplicate Employee Code is not allowed


------------------------------------------------------------
DELETE EMPLOYEE RULES
------------------------------------------------------------

After deleting an employee:
- The same Email can be reused
- The same Employee Code can be reused

If an existing (active) employee already has the same:
- Email OR
- Employee Code

The system will show an error message:
"Email already exists"
"Employee Code already exists"


------------------------------------------------------------
TECHNOLOGIES USED
------------------------------------------------------------

- ASP.NET Core MVC
- Dapper 
- SQL Server
- Bootstrap 5
- jQuery


------------------------------------------------------------
FEATURES
------------------------------------------------------------

- Role-based authentication
- Session management
- Employee CRUD operations
- Unique employee code validation
- Email validation
- Modal-based delete confirmation
- Automatic database migration and seeding

------------------------------------------------------------

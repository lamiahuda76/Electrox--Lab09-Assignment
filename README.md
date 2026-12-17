# ElectroX – Electronics Exchange and Auction System

## OOP2 Individual Lab 09 Assignment

### Technologies
- C#
- Windows Forms (.NET Framework 4.8)
- Microsoft SQL Server
- Visual Studio Community 2026

### User Roles
- Super Admin
- Admin
- Customer

### Implemented Features
- Role-based login
- User registration and validation
- Individual role-based dashboards
- Session management
- User search and role filtering
- Account approval and suspension
- Pending and suspended login prevention
- Three failed login attempts restriction
- Parameterized SQL queries
- Salted password hashing
- Logout functionality

### OOP Concepts
- Abstraction
- Encapsulation
- Inheritance
- Polymorphism
- Method Overriding
- Repository Pattern

### Database
Database Name: ElectroXDB

### Database Schema Diagram

![Database Schema](Screenshots/DatabaseSchema.png)

Tables:
- Users
- Businesses

### How to Run
1. Download the repository.
2. Create ElectroXDB in SQL Server if it does not exist.
3. Execute the provided ElectroXDB.sql script.
4. Open the .csproj file in Visual Studio.
5. Configure the connection string in App.config.
6. Build and run the application.

### Assignment Scope
This assignment focuses on Lab 09: Role with
Session, Authentication, Registration and Security.

Full marketplace, auction and exchange functionality
is outside the scope of this individual assignment.

## Video Demonstration

[Watch the ElectroX Lab 09 Demonstration]
https://drive.google.com/file/d/1YbGytasIkgOMk53utGCMUjBJwS0I58Fd/view?usp=sharing

## Application Screenshots

### Login Page
![Login](Screenshots/Login.png)

### Registration Form
![Registration](Screenshots/Registration.png)

### Admin Dashboard
![Admin Dashboard](Screenshots/AdminDashboard.png)

### Customer Dashboard
![Customer Dashboard](Screenshots/CustomerDashboard.png)

### Super Admin Dashboard
![Super Admin Dashboard](Screenshots/SuperAdminDashboard.png)

### User Management
![User Management](Screenshots/UserManagement.png)

### SQL Injection Prevention
![Security Testing](Screenshots/SecurityTesting.png)

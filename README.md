# WorkforceHub

## 📌 Project Overview

WorkforceHub is a Workforce Management System developed using **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**.

The application helps organizations manage employees, departments, leave requests, authentication, and audit logs through a centralized platform.

The project follows **Clean Architecture**, **Repository Pattern**, **Dependency Injection**, and **Service Layer Architecture** to ensure maintainability, scalability, and clean code practices.

---

## 🚀 Features

### Employee Management
- Add Employee
- Update Employee
- Delete Employee
- View Employee Details

### Department Management
- Create Department
- Edit Department
- Delete Department
- View Department List

### Leave Management
- Apply Leave
- Track Leave Requests
- Manage Leave Records

### Authentication & Security
- JWT Authentication
- Secure Login System
- Session Management
- Role-Based Access

### Audit Logging
- User Activity Tracking
- Change Monitoring

---

## 🛠 Technology Stack

### Backend
- ASP.NET Core MVC
- C#
- .NET 8

### Database
- SQL Server
- Entity Framework Core

### Design Patterns
- Repository Pattern
- Service Layer Pattern
- Dependency Injection

### Security
- JWT Authentication
- Session-Based User Tracking

### Version Control
- Git
- GitHub

---

## 🏗 Project Architecture

```text
WorkforceHub.Web
        │
        ▼
WorkforceHub.Core
        │
        ▼
WorkforceHub.Infrastructure
        │
        ▼
SQL Server Database
```

### Core Layer
- Entities
- DTOs
- Interfaces

### Infrastructure Layer
- Repositories
- Services
- Database Context

### Presentation Layer
- Controllers
- Views
- Razor Pages

---

## 🗄 Database Tables

```text
Users
Roles
Employees
Departments
Leaves
AuditLogs
```

---

## 🔐 Security Implementation

The application uses **JWT Authentication** for secure user login and authorization.

### Security Features
- Token Generation
- User Authentication
- Secure Session Storage
- Role-Based Authorization
- Protected Routes

---

## 📋 Project Modules

### Employee Module
Manage employee records and workforce information.

### Department Module
Manage departments and organizational structure.

### Leave Module
Handle employee leave requests and approvals.

### Audit Log Module
Track user activities and system operations.

---

## 💡 Development Practices

This project follows:

- Object-Oriented Programming (OOP)
- SOLID Principles
- Clean Architecture
- Repository Pattern
- Dependency Injection
- Entity Framework Core
- Layered Architecture

---

## 🤖 AI Assistance

AI-assisted development tools such as GitHub Copilot were used for:

- Code Suggestions
- Refactoring Support
- Documentation Assistance
- Productivity Enhancement

---

## 🔮 Future Enhancements

- Role-Based Dashboard
- Email Notifications
- Azure Deployment
- Docker Containerization
- GitHub Actions CI/CD Pipeline
- Advanced Reporting & Analytics

---

## ▶ How to Run

### Prerequisites

- Visual Studio 2022 / 2026
- SQL Server
- .NET 8 SDK

### Clone Repository

```bash
git clone https://github.com/your-username/WorkforceHub.git
```

### Configure Database

Update the connection string inside:

```text
appsettings.json
```

### Apply Migrations

```powershell
Update-Database
```

### Run Application

```powershell
Ctrl + F5
```

### Login Credentials

Configure credentials in the Users table before login.

---

## 📷 Application Screenshots

### Login Page
(Add Screenshot)

### Dashboard
(Add Screenshot)

### Employee Management
(Add Screenshot)

### Department Management
(Add Screenshot)

### Leave Management
(Add Screenshot)

---

## 👨‍💻 Author

**Ashwin Raj**

Capstone Project Submission – WorkforceHub

---

## 📄 License

This project was developed for educational and learning purposes as part of the Capstone Project.

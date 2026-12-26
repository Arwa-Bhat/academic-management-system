 Academic Management System API

A robust "ASP.NET Core Web API" designed to manage academic operations including Students, Employees, Departments, Courses, Subjects, Semesters, and Users.

This project follows a "Clean layered architecture" and demonstrates real-world CRUD operations handled through MediatR and repositories.


  Features

*  User Registration
*  Student Management
*  Employee Management
*  Department Management
*  Course Management
*  Subject Management
*  Semester Management
*  Password hashing with BCrypt
*  Dependency Injection
*  Layered flow: Controller → MediatR Handler → Repository
  
  



 Tech Stack

* Framework: ASP.NET Core Web API
* Language: C#
* Architecture: Clean / Layered Architecture
* Database: SQL Server
* Data Access: Entity Framework Core
* Patterns: MediatR (commands and queries), Repository pattern
* Password Security: BCrypt
* API Testing: Postman



📂 Project Structure


/Api/Controllers        → API endpoints
/Application            → Business logic & service interfaces
/Domain                 → Entities, enums, DTOs
/Persistence        → DbContext, entity configurations, repositories


 📘 Courses API

| Method | Endpoint            | Description      |
| ------ | ------------------- | ---------------- |
| POST   | `/Course/Add`      | Add course       |
| PUT    | `/Course/Update` | Update course    |
| DELETE | `/Course/Delete/{id}` | Delete course    |
| GET    | `/Course/GetAll`      | Get all courses  |
| GET    | `/Course/GetById/{id}` | Get course by ID |



---

 🏫 Departments API

| Method | Endpoint                      | Description             |
| ------ | ----------------------------- | ----------------------- |
| POST   | `/Department/Add`            | Add department          |
| GET    | `/Department/GetAll`            | Get all departments     |
| GET    | `/Department/GetById/{id}`       | Get department by ID    |
| DELETE | `/Department/Delete/{id}`       | Delete department       |
| PUT    | `/Department/Update` | Update department |

---

👨‍💼 Employees API

| Method | Endpoint              | Description        |
| ------ | --------------------- | ------------------ |
| GET    | `/Employee/GetAll`      | Get all employees  |
| GET    | `/Employee/GetById/{id}` | Get employee by ID |
| POST   | `/Employee/Add`      | Add employee     |
| PUT    | `/Employee/Update` | Update employee    |
| DELETE | `/Employee/Delete/{id}` | Delete employee    |

---

👨‍🎓 Students API

| Method | Endpoint             | Description       |
| ------ | -------------------- | ----------------- |
| GET    | `/Student/GetAll`      | Get all students  |
| GET    | `/Student/GetById/{id}` | Get student by ID |
| POST   | `/Student/Add`      | Add student     |
| PUT    | `/Student/Update` | Update student    |
| DELETE | `/Student/Delete/{id}` | Delete student    |
---

## 📅 Semesters API

| Method | Endpoint              | Description        |
| ------ | --------------------- | ------------------ |
| POST   | `/Semester/Add`      | Add semester       |
| PUT    | `/Semester/Update` | Update semester    |
| DELETE | `/Semester/Delete/{id}` | Delete semester    |
| GET    | `/Semester/GetAll`      | Get all semesters  |
| GET    | `/Semester/GetById/{id}` | Get semester by ID |

---

 📚 Subjects API

| Method | Endpoint             | Description       |
| ------ | -------------------- | ----------------- |
| POST   | `/Subject/Add`      | Add subject       |
| PUT    | `/Subject/Update` | Update subject    |
| DELETE | `/Subject/Delete/{id}` | Delete subject    |
| GET    | `/Subject/GetAll`      | Get all subjects  |
| GET    | `/Subject/GetById/{id}	` | Get subject by ID |

---

 👤 Users API

| Method | Endpoint             | Description       |
| ------ | -------------------- | ----------------- |
| POST   | `/User/Add`      | Register a user      |



 ⚙️ Getting Started

1. Clone Repository.

2. Configure Database:
   Update connection string in:appsettings.json

3. Run DataBase Scripts:
   Given in BackupFile of Data Folder of Persistence Layer to create tables

4. Run the Application



 📄 License

This project is licensed under the MIT License.


 👨‍💻 Author:
Arwa Mushtaq

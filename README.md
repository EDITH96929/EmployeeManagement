# 👨‍💼 Employee Management System

A web-based Employee Management System built using ASP.NET MVC and SQL Server. This project allows users to manage employee records including adding, updating, viewing, and deleting employee details with a simple and user-friendly interface.

---

## 🚀 Features

* 🔐 User-friendly interface
* ➕ Add new employee details
* 📝 Update existing employee information
* 📋 View all employees
* ❌ Delete employee records
* 🖼️ Upload employee profile image
* 🔍 Search employee (optional)

---

## 🛠️ Tech Stack

* **Frontend:** HTML, CSS, Bootstrap
* **Backend:** ASP.NET MVC (C#)
* **Database:** SQL Server
* **Database Connectivity:** ADO.NET

---

## 📂 Project Structure

```
EmployeeManagementSystem/
│
├── Controllers/
│   ├── EmployeeController.cs
│
├── Models/
│   ├── Employee.cs
│
├── Views/
│   ├── Employee/
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Index.cshtml
│
├── Content/
│   ├── Images/
│
├── web.config
└── README.md
```

---

## 🧮 Database Design

### Employee Table

| Column Name | Data Type | Description     |
| ----------- | --------- | --------------- |
| EmployeeId  | INT (PK)  | Unique ID       |
| Name        | NVARCHAR  | Employee Name   |
| Age         | INT       | Employee Age    |
| Department  | NVARCHAR  | Department Name |
| ImagePath   | NVARCHAR  | Profile Image   |

---

## ⚙️ Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/EDITH96929/EmployeeManagementSystem.git
   ```

2. Open the project in **Visual Studio**

3. Create a database in **SQL Server**

4. Update connection string in `web.config`:

   ```xml
   <connectionStrings>
     <add name="conStr"
          connectionString="Data Source=YOUR_SERVER;Initial Catalog=YOUR_DB;Integrated Security=True"
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

5. Run the project (Press **F5**)

---

## 📸 Screenshots

(Add screenshots of your project UI here)

---

## 🎯 Purpose

This project was developed as part of academic learning to understand:

* ASP.NET MVC architecture
* CRUD operations
* Database connectivity using ADO.NET

---

## 📌 Future Improvements

* Add authentication system
* Improve UI/UX
* Add pagination and search filters
* Implement API integration

---

## 🙌 Author

* ** Sunil Kumar Swain **
* GitHub: https://github.com/EDITH96929

---

## ⭐ If you like this project

Give it a ⭐ on GitHub and share it!

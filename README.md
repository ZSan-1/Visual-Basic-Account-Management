# Account Management System (VB.NET)
A desktop application developed for user account administration, featuring a connection to a MySQL backend.

## 📊 Overview
Developed during my 1st Year (ITC124), this application provides a centralized platform for managing user credentials and profiles. It features a modern graphical user interface designed in Visual Basic, utilizing the .NET Framework to handle data-driven administrative tasks.

## 🚀 Key Features
- **Secure Authentication:** Integrated login system (`frmlogin.vb`) to gate access to the management dashboard.
- **User Dashboard:** A main navigation hub (`frmmain.vb`) for accessing various management modules.
- **Account Administration:** Dedicated interface (`frmaccounts.vb`) for viewing and managing existing user lists.
- **Data Entry:** Specialized form (`frmaddaccount.vb`) for registering new users with validation logic.
- **Database Integration:** Seamless connectivity to a MySQL database using the `MySql.Data.DLL` provider.

## 🛠 Tech Stack
- **Language:** Visual Basic (.NET)
- **Framework:** .NET Framework 4.7.2
- **IDE:** Visual Studio
- **Database:** MySQL (XAMPP / phpMyAdmin)
- **Assets:** Custom UI icons for intuitive navigation (Login, Logout, Management, Password).

## 📂 Project Structure
- `frmlogin.vb`: The security entry point for the application.
- `frmmain.vb`: The primary navigation interface.
- `frmaccounts.vb`: The module for viewing and managing account lists.
- `frmaddaccount.vb`: The interface for adding new user data.
- `Class1.vb`: Contains shared backend logic and database connection strings.
- `sql-database/tblaccounts.sql`: The database schema for local deployment.
- `ITC124-2024-CS2B-santos.sln`: The primary Visual Studio solution file.

## 💻 Setup & Installation
1. Install **XAMPP** and ensure the MySQL service is active.
2. Open **phpMyAdmin** and create a database (e.g., `db_accounts`).
3. Import the `tblaccounts.sql` file located in the `sql-database` folder.
4. Open the `.sln` file in **Visual Studio**.
5. Ensure the `MySql.Data.DLL` reference is correctly mapped in the project's References section.
6. Update the connection string in `Class1.vb` if your MySQL credentials differ from the default.
7. Build and run the project.

---
*This documentation was assisted by Gemini 3 Flash.*
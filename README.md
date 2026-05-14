# 📚 Advanced Library Management System

[![.NET Core](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/download)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4?logo=dotnet)](https://docs.microsoft.com/en-us/ef/core/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap)](https://getbootstrap.com/)
[![jQuery](https://img.shields.io/badge/jQuery-3.7-0769AD?logo=jquery)](https://jquery.com/)

A comprehensive, production-ready **Library Management System** built using **ASP.NET Core MVC 10.0**, **Entity Framework Core**, and **AJAX**. This project demonstrates advanced architectural patterns including the Repository Design Pattern, Generic Repositories, and seamless Single Page Application (SPA) interactions within an MVC framework.

---

## 🚀 Key Features

- **Dynamic Dashboard**: A modern, responsive interface for managing books, authors, and genres.
- **Full AJAX Integration**: Every CRUD operation (Add, Edit, Delete, List) is handled via jQuery AJAX. No full-page reloads, providing a smooth, app-like experience.
- **Repository Design Pattern**: Clean separation of concerns using `IGenericRepository<T>` and specific implementations for `Book`, `Author`, and `Genre`.
- **Advanced LINQ Queries**: Optimized data fetching with eager loading (`.Include()`), server-side filtering, and pagination.
- **Automated Database Lifecycle**: 
  - **Auto-Migrations**: Database schema is automatically applied on application startup.
  - **Smart Seeding**: Automatically populates the database with initial data (Authors, Genres, Books) if empty.
- **Robust Error Handling**: Centralized try-catch logic in controllers with meaningful JSON feedback for frontend interactions.
- **Modern UI/UX**: Styled with Bootstrap 5, featuring interactive modals, dynamic tables, and responsive navigation.

---

## 🛠️ Tech Stack

- **Backend**: ASP.NET Core MVC 10.0 (C#)
- **Database**: SQL Server (LocalDB)
- **ORM**: Entity Framework Core 10.0
- **Frontend**: Razor Views, HTML5, CSS3, JavaScript
- **Libraries**: jQuery 3.7.1, Bootstrap 5.3.3, Bootstrap Icons

---

## 🏗️ Architecture

The project follows a standard N-Tier architecture focused on modularity and testability:

1.  **Models**: Domain entities (`Book`, `Author`, `Genre`) with EF Core Data Annotations.
2.  **Data**: `ApplicationDbContext` with Fluent API configurations for relationships.
3.  **Repositories**:
    *   `IGenericRepository<T>`: Abstract interface for common CRUD operations.
    *   `GenericRepository<T>`: Base implementation.
    *   Specific Repositories: Custom logic like eager loading for `BookRepository`.
4.  **Controllers**: Async/Await actions handling business logic and returning JSON/Views.
5.  **Views**: Responsive Razor pages with embedded jQuery/AJAX logic.

---

## 📥 Installation & Setup

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or LocalDB (installed with Visual Studio)

### Steps
1.  **Clone the repository**:
    ```bash
    git clone https://github.com/yourusername/ADO.Net-Advanced-LibraryManagementSystem.git
    cd ADO.Net-Advanced-LibraryManagementSystem
    ```

2.  **Configure the connection string**:
    Open `LibraryManagement/appsettings.json` and verify the `DefaultConnection`. By default, it uses LocalDB:
    ```json
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LibraryManagementPracticeDb;Trusted_Connection=True;MultipleActiveResultSets=true"
    ```

3.  **Run the application**:
    ```bash
    dotnet run --project LibraryManagement
    ```
    *Note: The application will automatically create the database and seed initial data on first launch.*

---

## 📸 Screenshots

*(Add your screenshots here after hosting or running)*

---

## 🤝 Contributing

Contributions are welcome! If you'd like to improve the system:
1. Fork the Project.
2. Create your Feature Branch (`git checkout -b feature/AmazingFeature`).
3. Commit your Changes (`git commit -m 'Add some AmazingFeature'`).
4. Push to the Branch (`git push origin feature/AmazingFeature`).
5. Open a Pull Request.

---

## 📄 License

Distributed under the MIT License. See `LICENSE` for more information.

---

**Author**: [Your Name/Handle]  
**Assignment**: ADO.Net Day 23 - Practice Assignment

# 🚀 Task Manager API (ASP.NET Core)

A scalable **Task Management REST API** built using **C# and ASP.NET Core**, following clean architecture principles. This project demonstrates backend engineering skills including API design, database integration, and modular system architecture.

---

## 📌 Features

* Full CRUD operations for task management
* Pagination support for efficient data retrieval
* Clean architecture (Controllers, Services, Data layers)
* Entity Framework Core with SQLite database
* DTO-based design using AutoMapper
* Swagger UI for API testing and documentation
* Asynchronous operations using async/await
* Input validation using Data Annotations

---

## 🛠️ Tech Stack

* **Language:** C#
* **Framework:** ASP.NET Core Web API
* **Database:** SQLite
* **ORM:** Entity Framework Core
* **Mapping:** AutoMapper
* **API Testing:** Swagger

---

## 📂 Project Structure

```
Controllers/   → Handles HTTP requests  
Services/      → Business logic layer  
Models/        → Database entities  
DTOs/          → API request/response models  
Data/          → DbContext and configuration  
Mappings/      → AutoMapper profiles  
```

---

## ⚙️ Getting Started

### Prerequisites

* .NET 6 SDK or later

### Run the Project

```bash
dotnet run
```

### Access API

* Swagger UI → http://localhost:5000/

---

## 📡 API Overview

| Method | Endpoint        | Description               |
| ------ | --------------- | ------------------------- |
| GET    | /api/tasks      | Get all tasks (paginated) |
| GET    | /api/tasks/{id} | Get task by ID            |
| POST   | /api/tasks      | Create new task           |
| PUT    | /api/tasks/{id} | Update task               |
| DELETE | /api/tasks/{id} | Delete task               |

---

## 💡 Key Highlights

* Designed using **separation of concerns** for maintainability
* Implemented **DTO pattern** to decouple API and database models
* Used **EF Core** for efficient data handling
* Added **pagination** to handle large datasets

---

## 🚀 Future Improvements

* JWT Authentication & Authorization
* Role-based access control
* Cloud deployment (AWS/Azure)

---

## 👨‍💻 Author

**Vinayak Ojha**

* Email: [Ojhavinayak147@gmail.com](mailto:Ojhavinayak147@gmail.com)
* LinkedIn: (add your link)

---

> This project demonstrates backend development skills aligned with real-world enterprise application practices.

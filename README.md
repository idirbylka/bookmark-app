# Bookmark App

A simple full-stack application built with .NET 9, designed to demonstrate a clean structure with a Web API, a Blazor WebAssembly frontend, and a SQL Server database running in Docker.  
The goal of the project is to provide a minimal but functional setup that can be extended later.

---

## Overview

The application allows creating, editing, and deleting bookmarks.  
Data is stored in SQL Server, exposed through a REST API, and consumed by the Blazor frontend.

---

## Technologies Used

### Backend (BookmarkApi)
- ASP.NET Core Web API (.NET 9)
- Entity Framework Core (SQL Server provider)
- DataAnnotations validation
- Swagger UI
- CORS enabled
- Multi-stage Docker build

### Frontend (BookmarkFrontend)
- Blazor WebAssembly (.NET 9)
- HttpClient with DI
- EditForm, validation, and URL normalization
- Clean service layer for API communication

### Database
- SQL Server 2022 (Docker container)

---

## Project Structure

bookmark-app/
│
├── BookmarkApi/
│ ├── Controllers/
│ ├── Data/
│ ├── Models/
│ ├── Dockerfile
│ └── appsettings.json
│
├── BookmarkFrontend/
│ ├── Pages/
│ ├── Models/
│ ├── Services/
│ └── wwwroot/appsettings.Development.json
│
├── docker-compose.yml
├── .env
└── README.md
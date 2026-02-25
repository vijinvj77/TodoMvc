# Todo Razor Pages CRUD (ASP.NET Core)

A simple **server-rendered CRUD** application built with **ASP.NET Core Razor Pages** (no Angular yet).

## Why I’m Building This

I’m building this project as a **hands-on learning app** while transitioning from **PHP Laravel** to **.NET**. The goal is to get comfortable with the core ASP.NET way of doing things—project structure, Razor Pages, routing, model binding, validation, and the typical request/response flow—by implementing a small but complete CRUD module.

After this server-rendered version, the plan is to evolve the same domain (Todos) into:

1. **Persistent storage** using **Entity Framework Core + SQLite/SQL Server**
2. A **Web API** layer
3. An **Angular frontend** consuming the API

## Description

This app implements a basic **Todo** module with full CRUD operations:

- List all todos
- Create a new todo
- View todo details
- Edit an existing todo
- Delete a todo

The UI is rendered on the server using Razor (`.cshtml`) pages. Data is stored in an **in-memory repository**, so todos are lost when the application restarts. This is intentional to keep the first iteration simple and focused on learning Razor Pages.

## Tech Stack

- **ASP.NET Core** (Razor Pages)
- **Bootstrap** (via the default project template styling)
- **DataAnnotations** for validation

## Features

- Razor Pages routing (e.g. `/Todos/Edit/3`)
- Model binding with `[BindProperty]`
- Server-side validation using DataAnnotations
- Anti-forgery protection on form posts (default Razor Pages behavior)
- Separation of page UI (`.cshtml`) and page logic (`.cshtml.cs`)

## Project Structure (Key Files)

- `Models/TodoItem.cs`  
  Todo model with validation attributes.

- `Models/TodoRepository.cs`  
  In-memory repository implementing CRUD operations.

- `Pages/Todos/Index.cshtml` (+ `.cshtml.cs`)  
  List all todos.

- `Pages/Todos/Create.cshtml` (+ `.cshtml.cs`)  
  Create a new todo.

- `Pages/Todos/Details.cshtml` (+ `.cshtml.cs`)  
  View a single todo.

- `Pages/Todos/Edit.cshtml` (+ `.cshtml.cs`)  
  Update a todo.

- `Pages/Todos/Delete.cshtml` (+ `.cshtml.cs`)  
  Confirm and delete a todo.

## Getting Started

### Prerequisites

- Visual Studio 2022 (recommended) or VS Code
- .NET SDK installed (use the version your project targets)

### Run the App

1. Open the solution in Visual Studio
2. Press **F5** (or click **Run**)

### Open the Todos Page

Navigate to:

- `https://localhost:<port>/Todos`

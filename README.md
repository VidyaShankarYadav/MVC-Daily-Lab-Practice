# MVC Lab Practice

A beginner-friendly ASP.NET MVC 5 lab project for practicing controller actions, Razor views, `ViewData`, `ViewBag`, and collections.

## Features

- Demonstrates `ViewData` with a message and student details
- Demonstrates `ViewBag` with a message and employee details
- Displays a list of fruits from a controller collection
- Uses conventional ASP.NET MVC routing

## Available Pages

| Page | URL | MVC concepts demonstrated |
|---|---|---|
| Index 1 | `/Home/Index1` | `ViewData` |
| Index 2 | `/Home/Index2` | `ViewBag` |
| Student | `/Home/Student` | Student values using `ViewData` |
| Employee | `/Home/Employee` | Employee values using `ViewBag` |
| Fruit list | `/Home/Display` | Passing a `List<string>` through `ViewBag` |

The default route points to `Home/Index`, but this project does not currently contain an `Index` action. Open one of the URLs above or update `RouteConfig.cs` to choose a different default action.

## Technologies

- ASP.NET MVC 5.2.9
- ASP.NET Razor 3.2.9
- .NET Framework 4.8
- C#
- Visual Studio with IIS Express

## Getting Started

### Prerequisites

- Windows
- Visual Studio 2022 or later with the ASP.NET and web development workload
- IIS Express
- NuGet package restore enabled

### Run the Project

1. Clone or download the repository.
2. Open `MVCLabPractice.slnx` in Visual Studio.
3. Build the solution to restore NuGet packages.
4. Start the project with **Ctrl+F5** or by selecting **IIS Express**.
5. Add one of the URLs listed above to the local application address.

For example:

```text
http://localhost:58968/Home/Index1
http://localhost:58968/Home/Student
http://localhost:58968/Home/Employee
http://localhost:58968/Home/Display
```

The IIS Express port is configured in `MVCLabPractice/MVCLabPractice.csproj` and may differ in another Visual Studio environment.

## Project Structure

```text
MVCLabPractice/
├── App_Start/
│   └── RouteConfig.cs
├── Controllers/
│   └── HomeController.cs
├── Views/
│   └── Home/
│       ├── Index1.cshtml
│       ├── Index2.cshtml
│       ├── Student.cshtml
│       ├── Employee.cshtml
│       └── Display.cshtml
├── Global.asax
├── Web.config
└── packages.config
```

## MVC Basics Used

- **Controller:** handles requests and prepares data for views
- **View:** renders data using Razor syntax
- **ViewData:** stores key/value data shared with a view
- **ViewBag:** provides dynamic access to view data
- **Routing:** maps URLs to controller actions
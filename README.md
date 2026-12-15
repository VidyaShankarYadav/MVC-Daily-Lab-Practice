# MVC Lab Practice

A beginner-friendly ASP.NET MVC 5 lab project for practicing controller actions, Razor views, `ViewData`, `ViewBag`, and collections.

## Features

- Demonstrates `ViewData` and `ViewBag` with messages and record details
- Displays fruit and city collections in Razor views
- Demonstrates arithmetic calculations in a Razor view
- Calculates total marks and pass/fail status
- Shows `ViewData` and `ViewBag` used together
- Uses conventional ASP.NET MVC routing

## Available Pages

| Page | URL | MVC concepts demonstrated |
|---|---|---|
| Index 1 | `/Home/Index1` | `ViewData` |
| Index 2 | `/Home/Index2` | `ViewBag` |
| Student | `/Home/Student` | Student values using `ViewData` |
| Employee | `/Home/Employee` | Employee values using `ViewBag` |
| Fruit list | `/Home/Display` | Passing a `List<string>` through `ViewBag` |
| Fruit list with ViewData | `/Home/Display2` | Passing a `List<string>` through `ViewData` |
| City list | `/Home/DisplayCity` | Rendering `ViewData` in a separately named view |
| Calculator | `/Home/Calculator` | Sum, difference, product, and division in Razor |
| Result | `/Home/Result` | Total marks and pass/fail logic in Razor |
| Combined values | `/Home/Display4` | Using `ViewData` and `ViewBag` together |
| Mixed values | `/Home/Display5` | Combining `ViewData` and `ViewBag` in a view |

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
http://localhost:58968/Home/Index2
http://localhost:58968/Home/Student
http://localhost:58968/Home/Employee
http://localhost:58968/Home/Display
http://localhost:58968/Home/Display2
http://localhost:58968/Home/DisplayCity
http://localhost:58968/Home/Calculator
http://localhost:58968/Home/Result
http://localhost:58968/Home/Display4
http://localhost:58968/Home/Display5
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
│       ├── Display.cshtml
│       ├── Display2.cshtml
│       ├── Display3.cshtml
│       ├── Display4.cshtml
│       ├── Display5.cshtml
│       ├── Calculator.cshtml
│       └── Result.cshtml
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
- **Razor calculations:** performs arithmetic and conditional rendering in views
- **Collections:** passes `List<string>` data from a controller to a view
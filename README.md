# Contacts Management System

A C# application built using **Three-Tier Architecture**, designed to organize contact management operations while maintaining clean code structure and separation of concerns.

## Overview

The Contacts Management System is a project developed in C# using a layered architecture approach. It separates the application into three independent layers, making the code easier to maintain, understand, test, and extend.

## Architecture

The solution consists of three main layers:

### 1. Presentation Layer
**Project:** `ContactsConsoleApp`

- Provides the user interface through a console application.
- Handles user input and displays results.
- Communicates with the Business Layer to perform operations.

### 2. Business Layer
**Project:** `ContactsBusinessLayer`

- Contains the application's business logic.
- Processes and validates operations.
- Acts as an intermediary between the Presentation Layer and Data Access Layer.

### 3. Data Access Layer
**Project:** `ContactsDataAccessLayer`

- Handles data access and storage operations.
- Separates data-related operations from business logic.
- Provides the Business Layer with the required data access functionality.

## Project Structure

```text
Contacts-Management-System/
│
├── ContactsConsoleApp/
│   ├── ContactsConsoleApp.sln
│   └── ContactsConsoleApp-PresentationLayer.csproj
│
├── ContactsBusinessLayer/
│   └── ContactsBusinessLayer.csproj
│
├── ContactsDataAccessLayer/
│   └── ContactsDataAccessLayer.csproj
│
└── README.md
```

## Technologies Used

- C#
- .NET
- Visual Studio
- Three-Tier Architecture

## Getting Started

### Prerequisites

- Microsoft Visual Studio
- .NET Framework / .NET version compatible with the project

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/USERNAME/Contacts-Management-System.git
   ```

2. Open the solution file:

   `ContactsConsoleApp/ContactsConsoleApp.sln`

3. Make sure all three projects are loaded correctly.

4. Build the solution using Visual Studio.

5. Run the `ContactsConsoleApp` project.

## Architecture Flow

```text
Presentation Layer
        |
        v
Business Layer
        |
        v
Data Access Layer
```

Each layer has a specific responsibility, helping maintain a clean separation of concerns.

## Project Goals

- Apply Three-Tier Architecture in a practical C# project.
- Separate presentation, business logic, and data access.
- Improve code organization and maintainability.
- Practice working with multiple projects within a single Visual Studio Solution.

## Author

**Areej Malkawi**

---

*This project was developed as part of my journey in learning C# and software development.*

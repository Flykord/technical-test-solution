# CSharp WPF Exam

Clean C# WPF template project to be completed as a technical exam for hiring purposes.

## Software stack

Tools needed to work on:

- **Operative System**:
  - Microsoft Windows
- **Framework**:
  - [.NET Framework 4.7.2 (or greater)](https://dotnet.microsoft.com/es-es/download/dotnet-framework)
- ***IDE***:
  - [Visual Studio](https://visualstudio.microsoft.com/)
- **Build & Package**:
  - [Microsoft Build Tools 2015](https://www.microsoft.com/es-mx/download/details.aspx?id=48159)

## Statement

1. Import project to a personal git-based storage.
2. Create a branch to make changes:
   - Following the [technical statement](#technical-statement).
   - Meeting [requirements](requirements.md).
3. Compile and test.
4. Create a merge request (or pull request) for:
   - Describing changes
   - Reviewing changes
5. Share your solution.

## Technical statement

It is necessary to develop three minimal components for the ecosystem (solution):

- **A relational database** (with at least two related tables)
- **A data access layer** (using ORM)
- **A graphical user interface (*GUI*)** using WPF

Functionality requirements:

- Data access layer must permit:
  - Create, read, update and delete data through *ORM*.
- GUI must permit:
  - In form view:
    - *CRUD* (Create, read, update & delete) data through data access layer.
  - In report view:
    - Paginate data (in case of a lot of rows).
    - Group data under some criteria.
- The entire solution must log what happens in methods, to track all kinds of events (information, warnings, errors & debug).

## Documentation

Documentation must be completed inside the `Docs/` directory.

> Additional folders or documents may be added if needed, but the goal is to fully complete what is explicitly requested in each section.

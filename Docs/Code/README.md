# Code

This document should help the candidate understand what is expected regarding code structure, clarity, and quality. It serves as a checklist for maintainability and documentation through the code itself.

## Project Layout

> Describe how the code is organized across folders and layers, following separation of concerns.
> 
> Example:
> - `api/`: Contains backend logic, endpoints, and configurations.
> - `ui/`: WPF interface with MVVM structure.
> - Folders like `Controllers`, `ViewModels`, `Resources`, etc. should be used clearly.

- `database/`: Contains SQL Server scripts used to define the relational schema.
  - Includes tables for users, credit transactions, and application logs.
  - Designed to support CRUD operations and reporting (grouping and pagination).



## Expected Practices

> Mention the minimum architectural and design expectations that should be reflected in the implementation.
> 
> Example:
> - Apply MVVM pattern in the UI.
> - Use REST conventions in the API.
> - Apply design patterns where they make the structure clearer (e.g., Repository, Command).
>-`ui/`:
-Apply MVVM to manage project structure, contanins ViewModels and View folder to separate UI and Business Logic
-Services folder contains classes to manage UI external visual interaction as alerts or messages to keep simple the View logic
>-`database/`:
-Contains Database interaction logic to not communicate database directly from the ui system, all the logic and database logging events must be in database project

## Code Quality

> Explain what practices are expected in terms of maintainability, correctness, and structure.
> 
> Example:
> - No hardcoded values.
> - Exception handling must be clean and consistent.
> - Access modifiers must be explicit.
> - Logic must include logging.
> - Avoid redundant comments; use only when code is not self-explanatory.
>- CRUD operations contains exception handling to validate consistent user data consistency and DB repository communication.
>- All CRUD operations contains a log event to store user actions.
>- Some methods have explicit names therefore, it was not considered necessary to include an explicit comment.

## Clarity and Documentation

> The code itself must serve as documentation. This includes readable structure, understandable logic, and optional visual support.
> 
> Example:
> - Anyone reading the code should understand how the system works without asking.
> - Include simple UML diagrams if they help illustrate flow, responsibilities, or data relationships.
> - Maintain consistency in naming and structure so the project is easy to navigate.

...

# Requirements

## General

### Software concepts

- Functionality
- Reliability
- Usability
- Stability
- Efficiency
- Maintainability

### Architecture

- Transparency and coherence
- Separation of concerns between GUI, logic and data access layers
- Use of ORM
- Use of MVVM pattern
- Access modifiers to attributes and methods

## Specific

### Solution

- **Exception handling**: For catching runtime errors, forced exceptions, and user interruptions.
- **Non-hardcoded code**: Use constants or configuration files instead of hardcoded values.
- **Test use cases (or unit tests instead)**: To document the validations and ensure stability.
- **Logging**: Include debugging and tracking of logic execution using a logger.
- **Security**: Ensure proper access scoping on attributes and methods.
- **Naming**: Use coherent and meaningful names for variables, methods, and classes.

### Documentation

- **User**: Documentation for final users explaining how to use the application.
- **Implementation**: Documentation for IT/Operations team about how to deploy the application and make it runnable.
- **Code**: Comments and structure to help developers understand the codebase (classes, methods, business logic).
- **Tests**: Description of the tests (input and expected output) used to validate the application.

### Technical

- [Apache Log4net](https://logging.apache.org/log4net/)

## Workflow

- At least 8 commits.
- Each commit must be cellular.
- Each commit message must explain changes shortly and clearly.

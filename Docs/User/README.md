## User
> This document describes how an end user interacts with the application.
> It focuses on the available features through the user interface and how the application behaves during normal usage.

 ## Overview
> This is a desktop WPF application that allows users to:
> Manage application users (create, view, and delete users).
> View and analyze credit transaction records.
> Filter transaction reports by date range and optional user identifier.
> Review summarized totals for withdrawals and deposits.
> The application is designed for internal use and focuses on simplicity and clarity.

## Access and Startup
> The user starts the application by:
> Running the executable file, or
> Launching the project from Visual Studio.
> No installation or manual configuration is required.
> The application connects automatically to a local SQL Server database.
> The database and SQL Server service must be running before starting the application.

## Functionalities
> User Management
> Add new users by providing:
> Username
> Card number
> Is Active
> Creation Date
> View the list of existing users.
> Delete selected users after confirmation.

## Transaction Reporting
> View a list of credit transactions.
> Filter transactions by:
> Date range (From / To)
> Optional User ID
> Display transaction details including:
> Transaction ID
> User ID
> Amount
> Transaction type
> Date and time
> Totals Summary
> Automatically calculates and displays:
> Total withdrawals
> Total deposits
> Shows the number of records currently displayed.

## Interface Behavior
> The interface updates automatically when data is loaded or modified.
> User inputs are validated before processing.

## Feedback behavior:
> Errors are shown using modal dialogs.
> Critical errors are logged internally.
> The report view refreshes results when the Load Report button is pressed.
> If no filters are applied, all available records are shown.

## Limitations
> No authentication or role-based access control.
> The database connection is configured for local use only.
> No offline mode is available.
> Paging is basic and handled in memory.
> The UI is optimized for functionality rather than advanced visual styling.
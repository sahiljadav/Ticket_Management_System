# Student Project: Support Ticket System

This is my project for the Support Ticket Management system. I built the backend using ASP.NET Core and SQL Server to handle helpdesk tickets for a company.

## Project Overview
I created this API to allow:
- **Employees (Users)** to create tickets when they have issues.
- **Support Staff** to assign tickets to themselves and update the status.
- **Managers** to see everything and manage users.

## How to get it running
1.  You'll need SQL Server installed on your machine.
2.  Open the terminal in the project folder and run:
    ```bash
    dotnet ef database update
    ```
    (This creates the database tables for you automatically).
3.  Then just run the project:
    ```bash
    dotnet run
    ```

## Testing the API (Swagger)
I've set up Swagger so you can test it easily. When the app starts, it should open the Swagger UI at `/swagger`.

**Initial Login Info:**
- **Manager Email**: `manager@tickets.com`
- **Password**: `Admin123!`

*Note:* You have to log in first using the `POST /auth/login` endpoint. Since I used cookies, Swagger will remember you for the other calls.

## What I implemented
- **User Roles**: Manager, Support, and regular User roles.
- **Auth**: Cookie authentication with password hashing (BCrypt). No JWT used as requested.
- **Tickets**: Full CRUD for tickets, with status logic (Open -> In Progress -> Resolved -> Closed).
- **Logs**: Every time a status changes, it gets saved in a log table so we can track it.
- **Comments**: Users can leave comments on tickets.

I followed all the requirements for title/description length and transitions.

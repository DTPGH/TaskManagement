# Task Management API

Backend REST API for team task management (Trello/Jira-mini),
built to learn and showcase .NET backend skills.

## Tech stack
- .NET (10), ASP.NET Core Web API with Controllers (no Minimal APIs)
- EF Core + SQL Server (docker compose for local DB)
- JWT authentication, FluentValidation, xUnit, Serilog
- OpenAPI + Scalar for API docs

## Domain
- User, Project, ProjectMember (role: Owner/Member), TaskItem, Comment, Label
- TaskItem: title, description, status (Todo/InProgress/Done), priority,
  dueDate, assignee, project. TaskItem <-> Label is many-to-many.
- Rule: only project members can view or change tasks of that project.

## Structure
src/TaskManagement.Api/  Controllers/ Services/ Data/ Models/Entities Models/DTOs Middlewares/
tests/TaskManagement.Tests/

## Commands
- Build: dotnet build
- Run: dotnet run --project src/TaskManagement.Api
- Test: dotnet test
- Database: docker compose up -d
- Migration: dotnet ef migrations add <Name> --project src/TaskManagement.Api

## Conventions
- Controllers stay thin; business logic lives in Services behind interfaces.
- Never return entities from endpoints; always use DTOs.
- Use async/await with CancellationToken for all I/O.
- Errors are returned as ProblemDetails.
- Secrets only in user-secrets or environment variables.
- One logical change per commit, short imperative message.

## Learning mode
I am learning .NET backend. Explain the plan briefly before coding and
work in small steps. For core logic (entities, services, auth), describe
the approach and let me write it first, then review my code. When you do
write code, explain each part in simple English.
1. List of fields in TaskItem
   - Id (int, primary key)
   - Title (string, required, max length 200)
   - Description (string?, max length 500)
   - Status (TaskItemStatus enum: Todo, InProgress, Done; default: Todo)
   - Priority (TaskPriority enum: Low, Medium, High; default: Medium)
   - DueDate (DateTime?, optional)
   - AssigneeId (int?, foreign key to User)
   - ProjectId (int, foreign key to Project)
   - CreatedAt (DateTime, required, set by server = DateTime.UtcNow)
   - UpdatedAt (DateTime?, null until the task is updated)

2. Table with 5 endpoints for TaskItem management:

| Endpoint | Method | Description | Request Body | Response |
|----------|--------|-------------|--------------|----------|
| /api/tasks | GET | Get all tasks (filter by projectId later) | None | 200 OK: List of TaskItemResponse |
| /api/tasks/{id} | GET | Get a specific task by ID | None | 200 OK: TaskItemResponse or 404 Not Found |
| /api/tasks | POST | Create a new task | CreateTaskItemRequest | 201 Created: TaskItemResponse or 400 Bad Request |
| /api/tasks/{id} | PUT | Update an existing task | UpdateTaskItemRequest | 200 OK: TaskItemResponse or 404 Not Found or 400 Bad Request |
| /api/tasks/{id} | DELETE | Delete a task by ID | None | 204 No Content or 404 Not Found |


3. ERD - Mermaid diagram for TaskItem and related entities:
```mermaid
   erDiagram
    User ||--o{ ProjectMember : "joins"
    Project ||--|{ ProjectMember : "has"
    Project ||--o{ TaskItem : "contains"
    User |o--o{ TaskItem : "assigned to"
    TaskItem ||--o{ Comment : "has"
    User ||--o{ Comment : "writes"
    TaskItem ||--o{ TaskItemLabel : "tagged"
    Label ||--o{ TaskItemLabel : "used in"

    TaskItem {
        int Id PK
        string Title
        string? Description
        TaskItemStatus Status
        TaskPriority Priority
        DateTime? DueDate
        int? AssigneeId FK "nullable"
        int ProjectId FK
        Datetime CreatedAt
        Datetime? UpdatedAt

    }

```
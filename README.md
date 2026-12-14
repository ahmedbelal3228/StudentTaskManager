# Student Task Manager

A C# Windows Forms application for organizing study tasks, subjects, and subtasks. Data is saved locally using SQLite and loaded when the application starts.

## Features

- Add, edit, delete, complete, and reopen tasks.
- Set a task's name, description, optional due date, priority, and optional subject.
- View All Tasks, Today, Overdue, Upcoming, and Completed tasks.
- Filter tasks by subject, including tasks with no subject.
- Add and delete subjects through the Manage Subjects dialog.
- Add, rename, delete, complete, and reopen subtasks.
- Keep saved tasks, subjects, and subtasks after restarting the application.

Priorities are None, Low, Medium, and High. Completing subtasks does not automatically complete their parent task.

## Technologies

- C# and .NET 10
- Windows Forms
- SQLite
- Microsoft.Data.Sqlite (ADO.NET provider)

## Solution structure

| Project | Responsibility |
| --- | --- |
| `StudentTaskManager.Core` | Models, validation, task rules, and the in-memory task manager |
| `StudentTaskManager.Data` | SQLite connections, table creation, and database operations |
| `StudentTaskManager.WinForms` | Desktop interface and coordination of database and in-memory changes |
| `StudentTaskManager.ConsoleApp` | Earlier console interface |

SQLite persistence is connected to the WinForms application. The console interface is the earlier implementation and is not the database-enabled entry point.

## Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload and support for .NET 10
- .NET 10 SDK

No separate database server is required. NuGet restores the SQLite dependencies during the build.

## Get started

1. Copy this repository's URL from GitHub's **Code** menu.
2. In Visual Studio, select **Clone a repository**, paste the URL, choose a local folder, and select **Clone**.
3. Open the included solution file (`.sln` or `.slnx`) if it does not open automatically.
4. In Solution Explorer, right-click **StudentTaskManager.WinForms** and select **Set as Startup Project**.
5. Build the solution and allow NuGet package restoration to finish.
6. Run the application.

For a private repository, sign in with a GitHub account that has access. Use **Pull** to receive later changes from the team.

## Using the application

1. Enter a task name and select **Add Task**.
2. Select a task in the table to load its details in the right sidebar.
3. Edit its details and select **Save changes**.
4. Use **Complete**, **Reopen**, or **Delete** for the selected task.
5. Use **Manage Subjects** to add or delete subjects.
6. Use the subtask controls to add, rename, delete, or check subtasks. Subtask changes are saved through their own controls.

To remove a due date, uncheck the date picker. Select **No subject** to remove a subject assignment, or **None** for no priority. Save task detail changes afterward.

## Database

The application creates its database file and tables on startup if they do not exist:

```text
%LOCALAPPDATA%\StudentTaskManager\StudentTasks.db
```

Paste the folder path below into Windows File Explorer's address bar to find it:

```text
%LOCALAPPDATA%\StudentTaskManager
```

### Tables and relationships

| Table | Stored data | Relationship |
| --- | --- | --- |
| `Subjects` | Subject ID and name | One subject can have many tasks |
| `Tasks` | Task ID, name, description, optional date, priority, completion, and optional subject ID | A task may belong to a subject |
| `Subtasks` | Subtask ID, parent task ID, name, and completion | Each subtask belongs to one task |

- Deleting a subject keeps its tasks and clears their subject assignment (`ON DELETE SET NULL`).
- Deleting a task also deletes its saved subtasks (`ON DELETE CASCADE`).
- Database IDs identify saved records independently of their names or positions in a displayed list.
- SQL parameters carry user-entered values separately from SQL instructions.

### Local data

This is a single-user local application with no login or cloud synchronization. Separate Windows accounts normally have separate database files. People using the same Windows account share that account's application data.

Cloning the repository shares the source code, not another person's tasks. Each teammate starts with an empty local database. Keep personal database files and generated build folders (`bin` and `obj`) out of commits.

## Manual verification

When changing persistence code, verify the following across application restarts:

- Added subjects and tasks remain saved.
- Edited task details and optional values are restored.
- Completed and reopened task states are preserved.
- Subtask names, completion states, and parent assignments are preserved.
- Deleted records do not return.
- Deleting a subject keeps its tasks with no subject assigned.
- Task filters remain consistent after edits, completion, and deletion.

## Development checkpoint

The Git tag `winforms-before-database` marks the version before SQLite integration. It provides a starting point for revisiting database implementation while following the learning roadmap.


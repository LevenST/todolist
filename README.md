TodoListApp

A simple GUI to-do list manager written in C#.  

---

Requirements 

Runs using the .NET SDK (Requires .NET SDK)

Add Avalonia NuGet packages to your project
- dotnet add package Avalonia
- dotnet add package Avalonia.Desktop
- dotnet new install Avalonia.Templates

---

Features

- Add tasks
- Remove tasks
- Toggle completion status
- Set Priority for tasks
- Filter Tasks by priority
- Assign a mood to a task upon completion 
- Tasks save and load between sessions
- Clean simple (unstyled) GUI interface

---

How to Use

- Locate TodoListApp in terminal
- Use 'dotnet run' to begin the application
- Wait for the GUI to appear
- Interact with the GUI interface to create, remove and toggle tasks

---

TodoListApp/
├── Program.cs                     # Entry point
├── TodoAppWindow.axaml.cs         # Main loop
├── TodoManager.cs                 # Task Management logic
├── TodoItem.cs                    # Task Data Object
├── TodoAppWindow.axaml            # xaml styling
├── App.axaml                      # app axaml
├── app.manifest                   # app manifest
└── TodoListApp.csproj             # Project file
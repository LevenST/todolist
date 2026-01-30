using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;
using System.Linq;

namespace TodoListApp
{
    /// <summary>
    /// Manages TaskItem Storage
    /// Hanldes TaskItem logic including adding removing and toggling of tasks
    /// Handles saving and loading of tasks for each session 
    /// </summary>
    
    public class TodoManager
    {
        private List<TodoItem> tasks = [];
        public IReadOnlyList<TodoItem> Tasks => tasks.AsReadOnly();
        private const string FilePath = "tasks.json";

        // Add new task to task list 
        public void AddTask(string description, Priority priority)
        {
            tasks.Add(new TodoItem
            {
                Description = description,
                Priority = priority
            });

            SortTasks();
        }

        // Remove selected task from tasklist
        public void RemoveTask(int index)
        {
            if (index >= 0 && index < tasks.Count)
                tasks.RemoveAt(index);

            SortTasks();
        }

        // Toggle task completion status of selected task
        public void ToggleTask(int index)
        {
            if (index >= 0 && index < tasks.Count)
                tasks[index].IsDone = !tasks[index].IsDone;
        }

        // Set mood for a completed task
        public void SetTaskMood(int index, Mood mood)
        {
            if (index >= 0 && index < tasks.Count && tasks[index].IsDone)
            {
                tasks[index].Mood = mood;
            }
        }

    
        public void SortTasks()
        {
            // Sort tasks after toggling to maintain order
            tasks = [.. tasks
                .OrderByDescending(t => t.Priority)
                .ThenBy(t => t.IsDone)
                .ThenBy(t => t.Description)];
        }

        // Save tasks within the tasklist
        public void SaveTasks()
        {
            try
            {
                string json = JsonSerializer.Serialize(tasks);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving tasks: {ex.Message}");
            }
        }

        // Load tasklist tasks at the start of a new session
        // Sort tasks by prioritym, alphabetically and then by completion status 
        public void LoadTasks()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    var loadedTasks = JsonSerializer.Deserialize<List<TodoItem>>(json) ?? [];
                    if (loadedTasks == null || loadedTasks.Count <= 0)
                    {
                        tasks = [];
                        return;
                    }

                    // Sort: by priority descending, then by completion status, then alphabetically
                    tasks = loadedTasks
                        .OrderByDescending(t => t.Priority)
                        .ThenBy(t => t.IsDone)
                        .ThenBy(t => t.Description)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading tasks: {ex.Message}");
                tasks = [];
            }
        }
    }
}

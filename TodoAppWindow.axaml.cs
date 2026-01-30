using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using System.Threading.Tasks;

namespace TodoListApp
{
    /// <summary>
    /// Handles interaction within the GUI window 
    /// Calls functions such as Add, Remove and Toggle to be handled by the TodoManager
    /// Initialises required GUI components 
    /// </summary>
    public partial class TodoAppWindow : Window
    {
        private readonly TodoManager manager;
        private const string DefaultCategory = "General";

        public TodoAppWindow()
        {
            AvaloniaXamlLoader.Load(this);

            InitializeComponent();
            manager = new TodoManager();
            manager.LoadTasks();
            UpdateTaskList();
        }

        // Initialise controls from the axaml file
        private void InitializeComponent()
        {
            taskList = this.FindControl<ListBox>("taskList");
            newTaskText = this.FindControl<TextBox>("newTaskText");
            categoryText = this.FindControl<TextBox>("categoryText");
            addButton = this.FindControl<Button>("addButton");
            removeButton = this.FindControl<Button>("removeButton");
            toggleButton = this.FindControl<Button>("toggleButton");
            priorityCombo = this.FindControl<ComboBox>("priorityCombo");
            filterCombo = this.FindControl<ComboBox>("filterCombo");
            setCategoryButton = this.FindControl<Button>("setCategoryButton");
        }

        private static string NormalizeCategory(string? category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return DefaultCategory;
            return category.Trim();
        }

        // Add function: if input text exists, format and add the text as a new incomplete task
        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            string desc = "";
            if (!string.IsNullOrEmpty(newTaskText.Text))
                desc = newTaskText.Text.Trim();
            if (string.IsNullOrEmpty(desc))
                return;

            var category = NormalizeCategory(categoryText?.Text);
            
            // Get selected priority
            Priority priority = priorityCombo.SelectedIndex switch
            {
                0 => Priority.Low,
                2 => Priority.High,
                _ => Priority.Medium // Default to medium (index 1)
            };
            manager.AddTask(desc, priority, category);
            newTaskText.Text = "";
            if (categoryText != null)
                categoryText.Text = "";
            UpdateTaskList();
        }

        // Handle filter selection change
        private void OnFilterChanged(object? sender, SelectionChangedEventArgs e)
        {
            UpdateTaskList();
        }

        // Remove Function: remove the selected task if selected task is valid
        private void OnRemoveClick(object? sender, RoutedEventArgs e)
        {
            if (!TryGetSelectedTask(out var selectedTask))
                return;

            var actualIndex = manager.Tasks.ToList().IndexOf(selectedTask);
            manager.RemoveTask(actualIndex);
            UpdateTaskList();
        }

        // Toggle Function: toggle the completion status of the selected task if the selected task is valid
        private void OnToggleClick(object? sender, RoutedEventArgs e)
        {
            if (!TryGetSelectedTask(out var selectedTask))
                return;

            var actualIndex = manager.Tasks.ToList().IndexOf(selectedTask);
            
            // Check if task is being marked as complete
            bool wasIncomplete = !selectedTask.IsDone;
            manager.ToggleTask(actualIndex);
            
            /*
            // If task was just completed, show mood selection dialog
            if (wasIncomplete && selectedTask.IsDone)
            {
                var mood = await ShowMoodSelectionDialog();
                if (mood != Mood.None)
                {
                    manager.SetTaskMood(actualIndex, mood);
                }
            }*/
            
            manager.SortTasks();
            UpdateTaskList();         
        }

        private void OnSetCategoryClick(object? sender, RoutedEventArgs e)
        {
            if (!TryGetSelectedTask(out var selectedTask))
                return;

            var actualIndex = manager.Tasks.ToList().IndexOf(selectedTask);
            var category = NormalizeCategory(categoryText?.Text);
            manager.SetTaskCategory(actualIndex, category);
            UpdateTaskList();
        }

        private bool TryGetSelectedTask(out TodoItem task)
        {
            task = null!;

            if (taskList?.SelectedItem is not ListBoxItem lbi)
                return false;

            if (lbi.Tag is not TodoItem todo)
                return false;

            task = todo;
            return true;
        }

        // Show mood selection dialog
        /*
        private async Task<Mood> ShowMoodSelectionDialog()
        {
            var dialog = new Window
            {
                Title = "How did you feel about this task?",
                Width = 400,
                Height = 200,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var stackPanel = new StackPanel { Margin = new Avalonia.Thickness(10) };

            var textBlock = new TextBlock
            {
                Text = "Select your mood:",
                Margin = new Avalonia.Thickness(0, 0, 0, 10)
            };
            stackPanel.Children.Add(textBlock);

            var moodCombo = new ComboBox
            {
                Width = 200,
                SelectedIndex = 0
            };

            moodCombo.Items.Add("😊 Happy");
            moodCombo.Items.Add("😌 Satisfied");
            moodCombo.Items.Add("😐 Neutral");
            moodCombo.Items.Add("😤 Frustrated");
            moodCombo.Items.Add("😰 Stressed");

            stackPanel.Children.Add(moodCombo);

            var buttonPanel = new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                Margin = new Avalonia.Thickness(0, 10, 0, 0)
            };

            var okButton = new Button { Content = "OK", Width = 80, Margin = new Avalonia.Thickness(5) };
            var cancelButton = new Button { Content = "Cancel", Width = 80, Margin = new Avalonia.Thickness(5) };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            stackPanel.Children.Add(buttonPanel);

            dialog.Content = stackPanel;

            Mood selectedMood = Mood.None;

            okButton.Click += (s, e) =>
            {
                selectedMood = moodCombo.SelectedIndex switch
                {
                    0 => Mood.Happy,
                    1 => Mood.Satisfied,
                    2 => Mood.Neutral,
                    3 => Mood.Frustrated,
                    4 => Mood.Stressed,
                    _ => Mood.None
                };
                dialog.Close();
            };

            cancelButton.Click += (s, e) => dialog.Close();

            await dialog.ShowDialog(this);
            return selectedMood;
        }*/

        // Get filtered tasks based on selected filter
        private List<TodoItem> GetFilteredTasks()
        {
            var allTasks = manager.Tasks
                        .OrderByDescending(t => t.Priority)
                        .ThenBy(t => t.IsDone)
                        .ThenBy(t => t.Description)
                        .ToList();

            if (filterCombo?.SelectedIndex == null)
                return allTasks;

            return filterCombo.SelectedIndex switch
            {
                1 => allTasks.Where(t => t.Priority == Priority.Low).ToList(),
                2 => allTasks.Where(t => t.Priority == Priority.Medium).ToList(),
                3 => allTasks.Where(t => t.Priority == Priority.High).ToList(),
                _ => allTasks // Default to all tasks (index 0)
            };
        }

        // Update change made to tasks in the task list 
        // Is called after a function has been performed and on load
        private void UpdateTaskList()
        {
            if (taskList == null || taskList.Items == null)
                return;

            taskList.SelectedItem = null;
            taskList.Items.Clear();

            var tasks = GetFilteredTasks();

            var grouped = tasks
                .Select(t => new { Task = t, Category = NormalizeCategory(t.Category) })
                .GroupBy(x => x.Category, StringComparer.OrdinalIgnoreCase)
                .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var group in grouped)
            {
                // Category header (disabled so it doesn't interfere with selection)
                var headerBorder = new Border
                {
                    Background = Brushes.DimGray,
                    CornerRadius = new Avalonia.CornerRadius(6),
                    Padding = new Avalonia.Thickness(10, 6),
                    Margin = new Avalonia.Thickness(0, 10, 0, 4)
                };

                headerBorder.Child = new TextBlock
                {
                    Text = group.Key,
                    FontWeight = FontWeight.Bold,
                    Foreground = Brushes.White
                };

                taskList.Items.Add(new ListBoxItem
                {
                    Content = headerBorder,
                    IsEnabled = false
                });

                int withinCategoryIndex = 0;
                foreach (var entry in group
                             .OrderByDescending(x => x.Task.Priority)
                             .ThenBy(x => x.Task.IsDone)
                             .ThenBy(x => x.Task.Description))
                {
                    withinCategoryIndex++;

                    string moodEmoji = entry.Task.Mood switch
                    {
                        Mood.Happy => " 😊",
                        Mood.Satisfied => " 😌",
                        Mood.Neutral => " 😐",
                        Mood.Frustrated => " 😤",
                        Mood.Stressed => " 😰",
                        Mood.None => "",
                        _ => ""
                    };

                    var taskBorder = new Border
                    {
                        Background = Brushes.Transparent,
                        CornerRadius = new Avalonia.CornerRadius(6),
                        Padding = new Avalonia.Thickness(8, 6),
                        Margin = new Avalonia.Thickness(14, 2, 0, 2)
                    };

                    taskBorder.Child = new TextBlock
                    {
                        Text = $"{withinCategoryIndex}. {(entry.Task.IsDone ? "[x]" : "[ ]")} {entry.Task.Description}{moodEmoji}",
                        Foreground = entry.Task.Priority switch
                        {
                            Priority.Low => Brushes.Green,
                            Priority.High => Brushes.Red,
                            _ => Brushes.Yellow // Default to medium (index 1)
                        }
                    };

                    taskList.Items.Add(new ListBoxItem
                    {
                        Content = taskBorder,
                        Tag = entry.Task
                    });
                }
            }
        }

        // save tasks and close the program
        protected override void OnClosed(EventArgs e)
        {
            manager.SaveTasks();
            base.OnClosed(e);
        }
    }
}
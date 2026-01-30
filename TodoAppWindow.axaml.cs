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
            addButton = this.FindControl<Button>("addButton");
            removeButton = this.FindControl<Button>("removeButton");
            toggleButton = this.FindControl<Button>("toggleButton");
            priorityCombo = this.FindControl<ComboBox>("priorityCombo");
            filterCombo = this.FindControl<ComboBox>("filterCombo");
        }

        // Add function: if input text exists, format and add the text as a new incomplete task
        private void OnAddClick(object? sender, RoutedEventArgs e)
        {
            string desc = "";
            if (!string.IsNullOrEmpty(newTaskText.Text))
                desc = newTaskText.Text.Trim();
            if (string.IsNullOrEmpty(desc))
                return;
            
            // Get selected priority
            Priority priority = priorityCombo.SelectedIndex switch
            {
                0 => Priority.Low,
                2 => Priority.High,
                _ => Priority.Medium // Default to medium (index 1)
            };
            manager.AddTask(desc, priority);
            newTaskText.Text = "";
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
            if (taskList.SelectedIndex >= 0)
            {
                // Get the actual task index from the filtered list
                var filteredTasks = GetFilteredTasks();
                if (taskList.SelectedIndex < filteredTasks.Count)
                {
                    var selectedTask = filteredTasks[taskList.SelectedIndex];
                    var actualIndex = manager.Tasks.ToList().IndexOf(selectedTask);
                    manager.RemoveTask(actualIndex);
                    UpdateTaskList();
                }
            }
        }

        // Toggle Function: toggle the completion status of the selected task if the selected task is valid
        private void OnToggleClick(object? sender, RoutedEventArgs e)
        {
            if (taskList.SelectedIndex < 0)
                return;
            
            // Get the actual task index from the filtered list
            var filteredTasks = GetFilteredTasks();
            if (taskList.SelectedIndex >= filteredTasks.Count)
                return;
            
            var selectedTask = filteredTasks[taskList.SelectedIndex];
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

            taskList.Items.Clear();

            var tasks = GetFilteredTasks();

            for (int i = 0; i < tasks.Count; i++)
            {
                string moodEmoji = tasks[i].Mood switch
                {
                    Mood.Happy => " 😊",
                    Mood.Satisfied => " 😌",
                    Mood.Neutral => " 😐",
                    Mood.Frustrated => " 😤",
                    Mood.Stressed => " 😰",
                    Mood.None => "",
                    _ => ""
                };

                // Create a TextBlock for each task
                var textBlock = new TextBlock
                {
                    Text = $"{i + 1}. {(tasks[i].IsDone ? "[x]" : "[ ]")} {tasks[i].Description}{moodEmoji}",
                    Foreground = tasks[i].Priority switch
                    {
                        Priority.Low => Brushes.Green,
                        Priority.High => Brushes.Red,
                        _ => Brushes.Yellow // Default to medium (index 1)
                    }
                };

                taskList.Items.Add(textBlock);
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
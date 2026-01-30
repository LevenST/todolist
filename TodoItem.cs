namespace TodoListApp
{
    public enum Priority
    {
        Low,    // Will be green
        Medium, // Will be yellow
        High    // Will be red
    }

    public enum Mood
    {
        None,       // No mood assigned
        Happy,      // 😊
        Satisfied,  // 😌
        Neutral,    // 😐
        Frustrated, // 😤
        Stressed    // 😰
    }

    /// <summary>
    /// The TodoItem or 'task' object 
    /// Description - input text name of the task 
    /// IsDone - completion status of the task
    /// Priority - urgency rating of the task (low, medium, high)
    /// Mood - how the user felt about completing the task
    /// </summary>
    public class TodoItem
    {
        public string Description { get; set; } = "";
        public bool IsDone { get; set; } = false;
        public Priority Priority { get; set; } = Priority.Medium;
        public Mood Mood { get; set; } = Mood.None;
        public string Category { get; set; } = "";
    }
}
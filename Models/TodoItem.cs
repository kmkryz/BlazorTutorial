using System.ComponentModel.DataAnnotations;

namespace BlazorTutorial.Models;

public class TodoItem
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
    public string Title { get; set; } = "";
    
    public string Description { get; set; } = "";
    
    public bool IsCompleted { get; set; } = false;
    
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    
    public DateTime? DueDate { get; set; }
    
    public TodoPriority Priority { get; set; } = TodoPriority.Medium;
    
    public string GetPriorityClass()
    {
        return Priority switch
        {
            TodoPriority.Low => "text-success",
            TodoPriority.Medium => "text-warning",
            TodoPriority.High => "text-danger",
            _ => "text-secondary"
        };
    }
    
    public string GetPriorityText()
    {
        return Priority switch
        {
            TodoPriority.Low => "Low",
            TodoPriority.Medium => "Medium",
            TodoPriority.High => "High",
            _ => "Unknown"
        };
    }
}

public enum TodoPriority
{
    Low = 1,
    Medium = 2,
    High = 3
}

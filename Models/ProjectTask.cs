using System.Text.Json.Serialization;
using Microsoft.Maui.Graphics;

namespace TodoMauiApp.Models;

public class ProjectTask
{
    public int ID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty; // ← Новое для варианта 3
    public string Priority { get; set; } = "Low"; // ← Новое: Low, Medium, High (обязательно!)
    public bool IsCompleted { get; set; }

    [JsonIgnore]
    public int ProjectID { get; set; }

    // Для цвета рамки в списке (вариант 3!)
    [JsonIgnore]
    public Color PriorityColor => Priority switch
    {
        "High" => Colors.Red,
        "Medium" => Colors.Orange,
        "Low" => Colors.Green,
        _ => Colors.Gray
    };

    [JsonIgnore]
    public string PriorityDisplay => Priority switch
    {
        "High" => "Высокий",
        "Medium" => "Средний",
        "Low" => "Низкий",
        _ => "Неизвестно"
    };
}
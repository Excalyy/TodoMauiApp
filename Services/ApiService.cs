using System.Text;
using System.Text.Json;
using TodoMauiApp.Models; 

namespace TodoMauiApp.Services;

public class ApiService
{
    private readonly HttpClient _httpClient = new();
    private const string BaseUrl = "http://localhost:5246/api/TodoItems"; 

    public async Task<List<ProjectTask>> GetTasksAsync() 
    {
        try
        {
            var response = await _httpClient.GetAsync(BaseUrl);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<ProjectTask>>(json) ?? new List<ProjectTask>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"API ошибка: {ex.Message}");
            // Fallback на синтетику для варианта 3
            return GetSyntheticTasks();
        }
        return new List<ProjectTask>();
    }

    private static List<ProjectTask> GetSyntheticTasks()
    {
        return new List<ProjectTask>
        {
            new() { ID = 1, Title = "Сдать лабораторную MAUI", Description = "Вариант 3: трекер задач с приоритетами", Priority = "High" },
            new() { ID = 2, Title = "Купить продукты", Description = "Молоко, хлеб, яйца", Priority = "Medium", IsCompleted = true },
            new() { ID = 3, Title = "Прогулка с собакой", Description = "Парк 30 минут", Priority = "Low" }
        };
    }

    public async Task<ProjectTask> CreateTaskAsync(ProjectTask task)
    {
        try
        {
            var json = JsonSerializer.Serialize(task);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(BaseUrl, content);
            response.EnsureSuccessStatusCode();
            var resultJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<ProjectTask>(resultJson)!;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка создания: {ex.Message}");
            throw;
        }
    }

    public async Task UpdateTaskAsync(ProjectTask task)
    {
        try
        {
            var json = JsonSerializer.Serialize(task);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{BaseUrl}/{task.ID}", content);
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка обновления: {ex.Message}");
            throw;
        }
    }

    public async Task DeleteTaskAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка удаления: {ex.Message}");
            throw;
        }
    }
}
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoMauiApp.Data;
using TodoMauiApp.Models;
using TodoMauiApp.Services;

namespace TodoMauiApp.PageModels;

public partial class TaskDetailPageModel : ObservableObject, IQueryAttributable
{
    public const string ProjectQueryKey = "project";

    private ProjectTask? _task;
    private bool _canDelete;

    private readonly ProjectRepository _projectRepository;
    private readonly TaskRepository _taskRepository;
    private readonly ModalErrorHandler _errorHandler;
    private readonly ApiService _apiService; 

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty; // ← Новое

    [ObservableProperty]
    private string _priority = "Low"; // ← Новое

    [ObservableProperty]
    private bool _isCompleted;

    [ObservableProperty]
    private List<Project> _projects = [];

    [ObservableProperty]
    private Project? _project;

    [ObservableProperty]
    private int _selectedProjectIndex = -1;

    [ObservableProperty]
    private bool _isExistingProject;

    public TaskDetailPageModel(ProjectRepository projectRepository, TaskRepository taskRepository, ModalErrorHandler errorHandler, ApiService apiService) // ← Добавь ApiService
    {
        _projectRepository = projectRepository;
        _taskRepository = taskRepository;
        _errorHandler = errorHandler;
        _apiService = apiService; // ← Присвой
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        // Используем FireAndForgetSafeAsync без await
        LoadTaskAsync(query).FireAndForgetSafeAsync(_errorHandler);
    }

    private async Task LoadTaskAsync(IDictionary<string, object> query)
    {
        try
        {
            if (query.TryGetValue(ProjectQueryKey, out var project))
                Project = (Project)project;

            int taskId = 0;
            if (query.ContainsKey("id"))
            {
                taskId = Convert.ToInt32(query["id"]);
                _task = await _taskRepository.GetAsync(taskId);
                if (_task is null)
                {
                    _errorHandler.HandleError(new Exception($"Task Id {taskId} isn't valid."));
                    return;
                }
                Project = await _projectRepository.GetAsync(_task.ProjectID);
            }
            else
            {
                _task = new ProjectTask();
            }

            if (Project?.ID == 0)
            {
                IsExistingProject = false;
            }
            else
            {
                Projects = await _projectRepository.ListAsync();
                IsExistingProject = true;
            }

            if (Project is not null)
                SelectedProjectIndex = Projects.FindIndex(p => p.ID == Project.ID);
            else if (_task?.ProjectID > 0)
                SelectedProjectIndex = Projects.FindIndex(p => p.ID == _task.ProjectID);

            if (taskId > 0)
            {
                if (_task is null)
                {
                    _errorHandler.HandleError(new Exception($"Task with id {taskId} could not be found."));
                    return;
                }

                Title = _task.Title;
                Description = _task.Description ?? string.Empty;
                Priority = _task.Priority ?? "Low";
                IsCompleted = _task.IsCompleted;
                CanDelete = true;
            }
            else
            {
                _task = new ProjectTask()
                {
                    ProjectID = Project?.ID ?? 0,
                    Priority = "Low"
                };
            }
        }
        catch (Exception ex)
        {
            _errorHandler.HandleError(ex);
        }
    }

    public bool CanDelete
    {
        get => _canDelete;
        set
        {
            _canDelete = value;
            DeleteCommand.NotifyCanExecuteChanged();
        }
    }

    [RelayCommand]
    private async void Save() // ← void вместо Task, и весь код внутри
    {
        if (_task is null)
        {
            _errorHandler.HandleError(new Exception("Task or project is null. The task could not be saved."));
            return;
        }

        _task.Title = Title;
        _task.Description = Description;
        _task.Priority = Priority;
        _task.IsCompleted = IsCompleted;

        int projectId = Project?.ID ?? 0;
        if (Projects.Count > SelectedProjectIndex && SelectedProjectIndex >= 0)
            _task.ProjectID = projectId = Projects[SelectedProjectIndex].ID;

        try
        {
            if (_task.ID == 0)
            {
                var createdTask = await _apiService.CreateTaskAsync(_task);
                _task.ID = createdTask.ID;
            }
            else
            {
                await _apiService.UpdateTaskAsync(_task);
            }

            if (Project?.ID == projectId && !Project.Tasks.Contains(_task))
                Project.Tasks.Add(_task);

            await Shell.Current.GoToAsync("..?refresh=true");
            await AppShell.DisplayToastAsync("Задача сохранена");
        }
        catch (Exception ex)
        {
            _errorHandler.HandleError(ex);
        }
    }

    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task Delete()
    {
        if (_task is null)
        {
            _errorHandler.HandleError(new Exception("Task is null. The task could not be deleted."));
            return;
        }

        try
        {
            await _apiService.DeleteTaskAsync(_task.ID);

            if (Project?.Tasks.Contains(_task) == true)
                Project.Tasks.Remove(_task);

            await Shell.Current.GoToAsync("..?refresh=true");
            await AppShell.DisplayToastAsync("Задача удалена");
        }
        catch (Exception ex)
        {
            _errorHandler.HandleError(ex);
        }
    }
}
using CommunityToolkit.Mvvm.Input;
using TodoMauiApp.Models;

namespace TodoMauiApp.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}
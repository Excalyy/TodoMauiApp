using TodoMauiApp.Models;
using TodoMauiApp.PageModels;

namespace TodoMauiApp.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}
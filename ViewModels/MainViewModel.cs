using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using TodoCRUDApp.Models;
using TodoCRUDApp.Services;

namespace TodoCRUDApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ITodoService _todoService;
        private TodoItem? _selectedTodo;
        private string _newTodoTitle = "";
        private string _newTodoDescription = "";

        public ObservableCollection<TodoItem> TodoItems { get; } = new ObservableCollection<TodoItem>();

        public TodoItem? SelectedTodo
        {
            get => _selectedTodo;
            set
            {
                _selectedTodo = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CompletedCount));
            }
        }

        public string NewTodoTitle
        {
            get => _newTodoTitle;
            set
            {
                _newTodoTitle = value;
                OnPropertyChanged();
            }
        }

        public string NewTodoDescription
        {
            get => _newTodoDescription;
            set
            {
                _newTodoDescription = value;
                OnPropertyChanged();
            }
        }

        public int CompletedCount => TodoItems.Count(t => t.IsCompleted);

        public RelayCommand AddTodoCommand { get; }
        public RelayCommand DeleteTodoCommand { get; }
        public RelayCommand LoadTodosCommand { get; }
        public RelayCommand UpdateTodoCommand { get; }

        public MainViewModel()
        {
            _todoService = new TodoService();

            AddTodoCommand = new RelayCommand(async () => await AddTodoAsync(), CanAddTodo);
            DeleteTodoCommand = new RelayCommand(async () => await DeleteTodoAsync(), CanDeleteTodo);
            LoadTodosCommand = new RelayCommand(async () => await LoadTodosAsync());
            UpdateTodoCommand = new RelayCommand(async () => await UpdateTodoAsync(), CanUpdateTodo);

            // Load initial data
            LoadTodosCommand.Execute(null);
        }

        private async Task LoadTodosAsync()
        {
            var todos = await _todoService.GetAllTodosAsync();
            TodoItems.Clear();
            foreach (var todo in todos)
            {
                TodoItems.Add(todo);
            }
            OnPropertyChanged(nameof(CompletedCount));
        }

        private async Task AddTodoAsync()
        {
            var newTodo = new TodoItem
            {
                Title = NewTodoTitle,
                Description = NewTodoDescription
            };

            await _todoService.AddTodoAsync(newTodo);
            NewTodoTitle = "";
            NewTodoDescription = "";
            await LoadTodosAsync();
        }

        private bool CanAddTodo() => !string.IsNullOrWhiteSpace(NewTodoTitle);

        private async Task DeleteTodoAsync()
        {
            if (SelectedTodo != null)
            {
                await _todoService.DeleteTodoAsync(SelectedTodo.Id);
                SelectedTodo = null;
                await LoadTodosAsync();
            }
        }

        private bool CanDeleteTodo() => SelectedTodo != null;

        private async Task UpdateTodoAsync()
        {
            if (SelectedTodo != null)
            {
                await _todoService.UpdateTodoAsync(SelectedTodo);
                OnPropertyChanged(nameof(CompletedCount));
            }
        }

        private bool CanUpdateTodo() => SelectedTodo != null;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using TaskManager.Models;
using TaskManager.Services;
using TaskManager.Views;

namespace TaskManager.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly List<TaskViewModel> _allTasks = new();

        public ObservableCollection<TaskViewModel> Tasks { get; } = new();

        public string[] Categories { get; } = { "Работа", "Учёба", "Личное" };
        public string[] Priorities { get; } = { "Низкий", "Средний", "Высокий" };

        private TaskViewModel? _selectedTask;
        public TaskViewModel? SelectedTask
        {
            get => _selectedTask;
            set { _selectedTask = value; OnPropertyChanged(); }
        }

        private string _newTitle = "";
        public string NewTitle
        {
            get => _newTitle;
            set { _newTitle = value; OnPropertyChanged(); }
        }

        private string _newCategory = "Работа";
        public string NewCategory
        {
            get => _newCategory;
            set { _newCategory = value; OnPropertyChanged(); }
        }

        private string _newPriority = "Средний";
        public string NewPriority
        {
            get => _newPriority;
            set { _newPriority = value; OnPropertyChanged(); }
        }

        private string _searchText = "";
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterWork;
        public bool FilterWork
        {
            get => _filterWork;
            set { _filterWork = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterStudy;
        public bool FilterStudy
        {
            get => _filterStudy;
            set { _filterStudy = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterPersonal;
        public bool FilterPersonal
        {
            get => _filterPersonal;
            set { _filterPersonal = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterHigh;
        public bool FilterHigh
        {
            get => _filterHigh;
            set { _filterHigh = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterMedium;
        public bool FilterMedium
        {
            get => _filterMedium;
            set { _filterMedium = value; OnPropertyChanged(); ApplyFilters(); }
        }

        private bool _filterLow;
        public bool FilterLow
        {
            get => _filterLow;
            set { _filterLow = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public string StatsText =>
            $"Выполнено: {_allTasks.Count(t => t.IsDone)} из {_allTasks.Count}";

        public double ProgressPercent =>
            _allTasks.Count == 0 ? 0 : 100.0 * _allTasks.Count(t => t.IsDone) / _allTasks.Count;

        public RelayCommand AddCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand ToggleDoneCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand ClearAllCommand { get; }
        public RelayCommand ExportCommand { get; }
        public RelayCommand ImportCommand { get; }

        public MainViewModel()
        {
            AddCommand = new RelayCommand(AddTask);
            DeleteCommand = new RelayCommand(DeleteTask, () => SelectedTask != null);
            ToggleDoneCommand = new RelayCommand(ToggleDone, () => SelectedTask != null);
            EditCommand = new RelayCommand(EditTask, () => SelectedTask != null);
            ClearAllCommand = new RelayCommand(ClearAll, () => _allTasks.Count > 0);
            ExportCommand = new RelayCommand(ExportJson);
            ImportCommand = new RelayCommand(ImportJson);

            LoadTasks();
        }

        private void LoadTasks()
        {
            try
            {
                using var db = new AppDbContext();
                foreach (var item in db.Tasks.OrderBy(t => t.Id).ToList())
                {
                    var vm = new TaskViewModel(item);
                    vm.IsDoneChanged += OnIsDoneChanged;
                    _allTasks.Add(vm);
                }
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }

            ApplyFilters();
            UpdateStats();
        }

        private void OnIsDoneChanged(TaskViewModel task)
        {
            try
            {
                using var db = new AppDbContext();
                db.Tasks.Update(task.Model);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
            }
            UpdateStats();
        }

        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTitle))
            {
                MessageBox.Show("Введите название задачи.", "Проверка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var item = new TaskItem
            {
                Title = NewTitle.Trim(),
                Description = "",
                Category = NewCategory,
                Priority = NewPriority,
                IsDone = false,
                CreatedDate = DateTime.Now
            };

            try
            {
                using var db = new AppDbContext();
                db.Tasks.Add(item);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
                return;
            }

            var vm = new TaskViewModel(item);
            vm.IsDoneChanged += OnIsDoneChanged;
            _allTasks.Add(vm);

            NewTitle = "";
            ApplyFilters();
            UpdateStats();
        }

        private void DeleteTask()
        {
            if (SelectedTask == null) return;

            var result = MessageBox.Show(
                $"Удалить задачу \"{SelectedTask.Title}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = new AppDbContext();
                db.Tasks.Remove(SelectedTask.Model);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
                return;
            }

            _allTasks.Remove(SelectedTask);
            SelectedTask = null;
            ApplyFilters();
            UpdateStats();
        }

        private void ToggleDone()
        {
            if (SelectedTask == null) return;
            SelectedTask.IsDone = !SelectedTask.IsDone;
        }

        private void EditTask()
        {
            if (SelectedTask == null) return;

            var window = new TaskEditWindow(SelectedTask)
            {
                Owner = Application.Current.MainWindow
            };

            if (window.ShowDialog() == true)
            {
                try
                {
                    using var db = new AppDbContext();
                    db.Tasks.Update(SelectedTask.Model);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    ShowDbError(ex);
                }

                SelectedTask.Refresh();
                ApplyFilters();
                UpdateStats();
            }
        }

        private void ClearAll()
        {
            var result = MessageBox.Show(
                "Удалить ВСЕ задачи? Это действие нельзя отменить.",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                using var db = new AppDbContext();
                db.Tasks.RemoveRange(db.Tasks);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
                return;
            }

            _allTasks.Clear();
            SelectedTask = null;
            ApplyFilters();
            UpdateStats();
        }

        private void ExportJson()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json",
                FileName = "tasks.json"
            };
            if (dialog.ShowDialog() != true) return;

            try
            {
                var list = _allTasks.Select(t => t.Model).ToList();
                new JsonService().Export(dialog.FileName, list);
                MessageBox.Show($"Экспортировано задач: {list.Count}", "Экспорт",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ImportJson()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json"
            };
            if (dialog.ShowDialog() != true) return;

            List<TaskItem> imported;
            try
            {
                imported = new JsonService().Import(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось прочитать файл: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            imported = imported.Where(t => !string.IsNullOrWhiteSpace(t.Title)).ToList();

            foreach (var item in imported)
            {
                item.Id = 0;
                item.Category ??= "Личное";
                item.Priority ??= "Средний";
            }

            try
            {
                using var db = new AppDbContext();
                db.Tasks.AddRange(imported);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowDbError(ex);
                return;
            }

            _allTasks.Clear();
            Tasks.Clear();
            SelectedTask = null;
            LoadTasks();

            MessageBox.Show($"Импортировано задач: {imported.Count}", "Импорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ApplyFilters()
        {
            IEnumerable<TaskViewModel> query = _allTasks;

            if (FilterWork || FilterStudy || FilterPersonal)
            {
                query = query.Where(t =>
                    (FilterWork && t.Category == "Работа") ||
                    (FilterStudy && t.Category == "Учёба") ||
                    (FilterPersonal && t.Category == "Личное"));
            }

            if (FilterHigh || FilterMedium || FilterLow)
            {
                query = query.Where(t =>
                    (FilterHigh && t.Priority == "Высокий") ||
                    (FilterMedium && t.Priority == "Средний") ||
                    (FilterLow && t.Priority == "Низкий"));
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var text = SearchText.Trim();
                query = query.Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase));
            }

            var selected = SelectedTask;
            Tasks.Clear();
            foreach (var task in query)
                Tasks.Add(task);

            if (selected != null && Tasks.Contains(selected))
                SelectedTask = selected;
        }

        private void UpdateStats()
        {
            OnPropertyChanged(nameof(StatsText));
            OnPropertyChanged(nameof(ProgressPercent));
        }

        private void ShowDbError(Exception ex)
        {
            MessageBox.Show("Ошибка доступа к базе данных: " + ex.Message,
                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
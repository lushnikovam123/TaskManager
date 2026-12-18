using System;
using TaskManager.Models;

namespace TaskManager.ViewModels
{
    public class TaskViewModel : ViewModelBase
    {
        public TaskItem Model { get; }

        public TaskViewModel(TaskItem model)
        {
            Model = model;
        }

        public int Id => Model.Id;

        public string Title
        {
            get => Model.Title;
            set { Model.Title = value; OnPropertyChanged(); }
        }

        public string Description
        {
            get => Model.Description;
            set { Model.Description = value; OnPropertyChanged(); }
        }

        public string Category
        {
            get => Model.Category;
            set
            {
                Model.Category = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CategoryPriority));
            }
        }

        public string Priority
        {
            get => Model.Priority;
            set
            {
                Model.Priority = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CategoryPriority));
            }
        }

        public bool IsDone
        {
            get => Model.IsDone;
            set
            {
                if (Model.IsDone == value) return;
                Model.IsDone = value;
                OnPropertyChanged();
                IsDoneChanged?.Invoke(this);
            }
        }

        public DateTime CreatedDate => Model.CreatedDate;

        public string CategoryPriority => $"{Priority} / {Category}";

        public event Action<TaskViewModel>? IsDoneChanged;

        public void Refresh()
        {
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Description));
            OnPropertyChanged(nameof(Category));
            OnPropertyChanged(nameof(Priority));
            OnPropertyChanged(nameof(CategoryPriority));
        }
    }
}
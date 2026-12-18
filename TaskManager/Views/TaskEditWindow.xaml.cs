using System.Windows;
using TaskManager.ViewModels;

namespace TaskManager.Views
{
    public partial class TaskEditWindow : Window
    {
        private readonly TaskViewModel _task;

        public TaskEditWindow(TaskViewModel task)
        {
            InitializeComponent();
            _task = task;

            CategoryBox.Items.Add("Работа");
            CategoryBox.Items.Add("Учёба");
            CategoryBox.Items.Add("Личное");

            PriorityBox.Items.Add("Низкий");
            PriorityBox.Items.Add("Средний");
            PriorityBox.Items.Add("Высокий");

            TitleBox.Text = _task.Title;
            DescriptionBox.Text = _task.Description;
            CategoryBox.SelectedItem = _task.Category;
            PriorityBox.SelectedItem = _task.Priority;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text))
            {
                ErrorText.Visibility = Visibility.Visible;
                return;
            }

            _task.Title = TitleBox.Text.Trim();
            _task.Description = DescriptionBox.Text.Trim();
            _task.Category = CategoryBox.SelectedItem?.ToString() ?? "Личное";
            _task.Priority = PriorityBox.SelectedItem?.ToString() ?? "Средний";

            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace TaskManager
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> _tasks = new ObservableCollection<TaskItem>();

        public MainWindow()
        {
            InitializeComponent();

            TasksListView.ItemsSource = _tasks;
            AddTestData();
            UpdateStats();
        }

        private void AddTestData()
        {
            _tasks.Add(new TaskItem("Изучить основы C#"));
            _tasks.Add(new TaskItem("Создать WPF приложение"));
            _tasks.Add(new TaskItem("Написать лабораторную работу"));
            _tasks.Add(new TaskItem("Сделать презентацию"));
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            string newTaskTitle = NewTaskTextBox.Text.Trim();

            if (!string.IsNullOrWhiteSpace(newTaskTitle))
            {
                _tasks.Add(new TaskItem(newTaskTitle));
                NewTaskTextBox.Text = string.Empty;
                UpdateStats();
            }
        }

        private void NewTaskTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddButton_Click(sender, e);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            TaskItem task = btn?.Tag as TaskItem;

            if (task != null && _tasks.Contains(task))
            {
                _tasks.Remove(task);
                UpdateStats();
            }
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            TaskItem task = checkBox?.DataContext as TaskItem;

            if (task != null)
            {
                // Обновляем зачеркивание текста
                UpdateTextDecoration(task, checkBox.IsChecked == true);
                UpdateStats();
            }
        }

        private void UpdateTextDecoration(TaskItem task, bool isCompleted)
        {
            // Находим контейнер элемента в ListView
            var container = TasksListView.ItemContainerGenerator.ContainerFromItem(task);
            if (container != null)
            {
                // Ищем TextBlock внутри элемента
                var contentPresenter = FindVisualChild<ContentPresenter>(container);
                if (contentPresenter != null)
                {
                    var textBlock = FindVisualChild<TextBlock>(contentPresenter);
                    if (textBlock != null && textBlock.Name == "TaskTextBlock")
                    {
                        if (isCompleted)
                        {
                            textBlock.TextDecorations = TextDecorations.Strikethrough;
                            textBlock.Foreground = System.Windows.Media.Brushes.Gray;
                        }
                        else
                        {
                            textBlock.TextDecorations = null;
                            textBlock.Foreground = System.Windows.Media.Brushes.Black;
                        }
                    }
                }
            }
        }

        // Вспомогательный метод для поиска дочерних элементов
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child != null && child is T)
                {
                    return (T)child;
                }
                else
                {
                    T childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        private void UpdateStats()
        {
            int total = _tasks.Count;
            int completed = _tasks.Count(t => t.IsCompleted);
            int active = total - completed;

            TotalTasksText.Text = $"Всего задач: {total}";
            ActiveTasksText.Text = $"Активных: {active}";
            CompletedTasksText.Text = $"Выполнено: {completed}";
        }
    }

    // Класс задачи
    public class TaskItem : INotifyPropertyChanged
    {
        private string _title;
        private bool _isCompleted;
        private DateTime _creationDate;

        public event PropertyChangedEventHandler? PropertyChanged;

        public TaskItem(string title)
        {
            _title = title;
            _isCompleted = false;
            _creationDate = DateTime.Now;
        }

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime CreationDate
        {
            get => _creationDate;
            set
            {
                if (_creationDate != value)
                {
                    _creationDate = value;
                    OnPropertyChanged();
                }
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

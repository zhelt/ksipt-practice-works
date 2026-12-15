using Avalonia.Controls;
using AvaloniaPracticeZheltov11112026.Context;
using AvaloniaPracticeZheltov11112026.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq;
using System.Reflection;

using Task = AvaloniaPracticeZheltov11112026.Models.Task;


namespace AvaloniaPracticeZheltov11112026
{
    public partial class MainWindow : Window
    {
        private Project? _selectedProject = null;
        private string _projectSearchBar = string.Empty;
        private string _taskSearchBar = string.Empty;
        private string? _ProjectFilterProperty = "Id";
        private string? _TaskFilterProperty = "Id";

        public MainWindow()
        {
            InitializeComponent();
            Load();

            ProjectFilterComboBox.ItemsSource = typeof(Project).GetProperties()
                .Where(
                    p => p.PropertyType == typeof(string) || 
                    !typeof(IEnumerable).IsAssignableFrom(p.PropertyType)
                )
                .Select(p => p.Name)
                .ToList();

            TaskFilterComboBox.ItemsSource = typeof(Task).GetProperties()
                .Where(
                    p => p.PropertyType == typeof(string) || 
                    !typeof(IEnumerable).IsAssignableFrom(p.PropertyType) && 
                    !typeof(Project).IsAssignableFrom(p.PropertyType)
                )
                .Select(p => p.Name)
                .ToList();
        }

        public void LoadProjects()
        {
            ZhbdContext context = new ZhbdContext();

            ProjectsList.ItemsSource = context.Projects
                .Where(p => p.Name.Contains(_projectSearchBar))
                .OrderBy(p => EF.Property<object>(p, _ProjectFilterProperty))
                .AsNoTracking()
                .ToList();
        }

        public void LoadTasks()
        {
            ZhbdContext context = new ZhbdContext();

            if (_selectedProject == null) ProjectsTasksList.ItemsSource = null;
            else
            {
                ProjectsTasksList.ItemsSource = context.Tasks
                    .Where(t => t.ProjectId == _selectedProject.Id)
                    .Where(t => t.Title.Contains(_taskSearchBar))
                    .OrderBy(t => EF.Property<object>(t, _TaskFilterProperty))
                    .AsNoTracking()
                    .ToList();
            }
        }

        public void Load()
        {
            LoadProjects();
            LoadTasks();
        }

        private void Button_LoadData(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Load();
        }

        public void DeleteProject(int id)
        {
            ZhbdContext context = new ZhbdContext();

            var project = context.Projects.Find(id);
            if (project == null) return;

            context.Projects.Remove(project);

            context.SaveChanges();
        }

        private async void Button_CreateProject(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            var editWindow = new EditProjectsWindow();
            await editWindow.ShowDialog(this);

            Load();
        }

        private void Button_DeleteProject(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Project project })
                return;

            DeleteProject(project.Id);
            Load();
        }

        private async void Button_EditProject(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Project project }) return;

            var editWindow = new EditProjectsWindow(project);
            await editWindow.ShowDialog(this);

            Load();
        }

        private void ProjectsList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            _selectedProject = (Project?)ProjectsList.SelectedItem;

            LoadTasks();
        }

        private void Button_DeleteTask(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Task task })
                return;

            DeleteProject(task.Id);
            LoadTasks();
        }

        private async void Button_EditTask(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Task task })
                return;

            ZhbdContext context = new ZhbdContext();

            var editWindow = new EditTaskWindow(context.Projects.AsNoTracking().ToList(), task);
            await editWindow.ShowDialog(this);

            LoadTasks();
        }

        private async void Button_CreateTask(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            if (sender is not Button)
                return;

            ZhbdContext context = new ZhbdContext();

            var editWindow = new EditTaskWindow(context.Projects.AsNoTracking().ToList());
            await editWindow.ShowDialog(this);

            LoadTasks();
        }

        private void ProjectSearchTextBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox)
                return;

            _projectSearchBar = textBox.Text ?? string.Empty;

            Load();
        }

        private void TaskSearchTextBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            if (sender is not TextBox textBox)
                return;

            _taskSearchBar = textBox.Text ?? string.Empty;

            LoadTasks();
        }

        private void ProjectFilterComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (ProjectFilterComboBox.SelectedItem is not string propertyName) return;

            if (propertyName is null) propertyName = "Id";

            _ProjectFilterProperty = propertyName;

            Load();
        }

        private void TaskFilterComboBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (sender is not ComboBox comboBox)
                return;

            if (TaskFilterComboBox.SelectedItem is not string propertyName) return;

            if (propertyName is null) propertyName = "Id";

            _TaskFilterProperty = propertyName;

            LoadTasks();
        }
    }
}
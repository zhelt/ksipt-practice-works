using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaPracticeZheltov11112026.Context;
using AvaloniaPracticeZheltov11112026.Models;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaPracticeZheltov11112026;

public partial class EditTaskWindow : Window
{
    public List<int> ProjectIDList = new List<int>();

    public EditTaskWindow()
    {
        InitializeComponent();
        DataContext = new Task();
    }

    public EditTaskWindow(List<Project> projects, Task? task = null)
    {
        InitializeComponent();
        DataContext = task ?? new Task();
        ProjectIDList = projects.Select(project => project.Id).ToList();
        Load();
    }

    private void Load()
    {
        ProjectComboBox.ItemsSource = ProjectIDList;
    }

    private void Button_Save(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: Task task }) 
            return;

        ZhbdContext context = new ZhbdContext();

        Task? task_ = context.Tasks.Find(task.Id);

        if (task_ == null)
        {
            context.Tasks.Add(task);
        }
        else
        {
            task_.Title = task.Title;
            task_.HourRate = task.HourRate;
            task_.ProjectId = task.ProjectId;
            task_.Hours = task.Hours;
        }

        context.SaveChanges();

        Close();
    }
}
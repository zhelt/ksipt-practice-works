using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaPracticeZheltov11112026.Context;
using AvaloniaPracticeZheltov11112026.Models;

namespace AvaloniaPracticeZheltov11112026;

public partial class EditProjectsWindow : Window
{
    public EditProjectsWindow()
    {
        InitializeComponent();
        DataContext = new Project();
    }
    public EditProjectsWindow(Project project)
    {
        InitializeComponent();
        DataContext = project;
    }

    private async void Button_Save(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is not Button button || button.DataContext is not Project project) return;

        ZhbdContext context = new ZhbdContext();

        Project? project_ = context.Projects.Find(project.Id);

        if (project_ == null)
        {
            context.Projects.Add(project);
        }
        else
        {
            project_.Name = project.Name;
            project_.Customer = project.Customer;
        }

        context.SaveChanges();

        Close();
    }
}
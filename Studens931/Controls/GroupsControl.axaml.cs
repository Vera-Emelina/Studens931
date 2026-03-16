using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Studens931.Classes;
using System.Linq;

namespace Studens931;

public partial class GroupsControl : UserControl
{
    public GroupsControl()
    {
        InitializeComponent();
        DgGroup.ItemsSource = ConnectionClass.connect.Groups.Include(g => g.IdSpecialityNavigation).ToList();
        Refresh();
    }
    private void Refresh()
    {
        DgGroup.ItemsSource = null;
        DgGroup.ItemsSource = ConnectionClass.connect.Groups.Include(g => g.IdSpecialityNavigation).ToList();
    }

    private void DgStudents_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {

    }

    private void BtnAdd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }

    private void BtnEdit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }

    private void BtnDelete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }
}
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
        DgGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
        Refresh();
    }
    private void Refresh()
    {
        DgGroup.ItemsSource = null;
        DgGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
    }

    private void DgStudents_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        BtnEdit_Click(sender, e);
    }

    private async void BtnAdd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new GroupsWindow();
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Group.Add(dialog.Group);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private async void BtnEdit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgGroup.SelectedItem is not Data.Group selected) return;

        var dialog = new GroupsWindow(selected);
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Group.Update(dialog.Group);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private void BtnDelete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgGroup.SelectedItem is not Data.Group selected) return;
        { 
          ConnectionClass.connect.Group.Remove(selected);
          ConnectionClass.connect.SaveChanges();
          Refresh();
        }
    }
}
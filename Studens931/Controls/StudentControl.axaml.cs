using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Studens931.Classes;
using System;
using System.Linq;


namespace Studens931;

public partial class StudentControl : UserControl
{
    public StudentControl()
    {
        //отвечает за вывод списка
        InitializeComponent();
        DgStudents.ItemsSource = ConnectionClass.connect.Users.ToList();
        Refresh();
    }

    private void Refresh()
    {
        DgStudents.ItemsSource = null;
        DgStudents.ItemsSource = ConnectionClass.connect.Users.ToList();
    }

    private void DgStudents_DoubleTapped(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        BtnEdit_Click(sender, e);
    }

    private async void BtnAdd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new StudentWindow();
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Users.Add(dialog.User);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private async void BtnEdit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgStudents.SelectedItem is not Data.User selected) return;

        var dialog = new StudentWindow(selected);
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Users.Update(dialog.User);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private void BtnDelete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgStudents.SelectedItem is not Data.User selected) return;

        ConnectionClass.connect.Users.Remove(selected);
        ConnectionClass.connect.SaveChanges();
        Refresh();
    }
}
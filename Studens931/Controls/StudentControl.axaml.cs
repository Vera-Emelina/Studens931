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
        DgStudents.ItemsSource = ConnectionClass.connect.Users.Include(g => g.IdGroupNavigation).ToList();
        Refresh();
    }

    private void Refresh()
    {
        DgStudents.ItemsSource = null;
        DgStudents.ItemsSource = ConnectionClass.connect.Users.Include(g => g.IdGroupNavigation).ToList();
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
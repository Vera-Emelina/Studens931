using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Studens931;

public partial class Speciality : UserControl
{
    public Speciality()
    {
        InitializeComponent();
        DgSpeciality.ItemsSource = ConnectionClass.connect.Specialities.ToList();
        Refresh();
    }
    private void Refresh()
    {
        DgSpeciality.ItemsSource = null;
        DgSpeciality.ItemsSource = ConnectionClass.connect.Specialities.ToList();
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

    private void BtnAdd_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}
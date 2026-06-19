using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Studens931.Data;

namespace Studens931;

public partial class SpecialityControl : UserControl
{
    internal string? NameSpeciality;

    public int? IdSpeciality { get; internal set; }

    public SpecialityControl()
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
        BtnEdit_Click(sender, e);
    }

    private async void BtnAdd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dialog = new SpecialityWindow();
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Specialities.Add(dialog.Speciality);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private async void BtnEdit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgSpeciality.SelectedItem is not Data.Speciality selected) return;

        var dialog = new SpecialityWindow(selected);
        var result = await dialog.ShowDialog<bool>(HomePage.Instance);

        if (result)
        {
            ConnectionClass.connect.Specialities.Update(dialog.Speciality);
            ConnectionClass.connect.SaveChanges();
            Refresh();
        }
    }

    private void BtnDelete_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DgSpeciality.SelectedItem is not Data.Speciality selected) return;

        ConnectionClass.connect.Specialities.Remove(selected);
        ConnectionClass.connect.SaveChanges();
        Refresh();
    }

    private void BtnAdd_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}
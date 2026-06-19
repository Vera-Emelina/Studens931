using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using Studens931.Data;
using System;
using System.Linq;

namespace Studens931;

public partial class StudentWindow : Window
{
    public User User { get; internal set; }
    public StudentWindow()
    {
        InitializeComponent();
        User = new User();
        CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
    }
    public StudentWindow(User student)
    {
        InitializeComponent();
        User = student;
        TxtFirstName.Text = student.Name;
        TxtLastName.Text = student.Fname;
        TxtPatronymic.Text = student.Patronumic;
        CmbxGroup.SelectedItem = ConnectionClass.connect.Group.Where(z => z.IdGroup == student.IdGroup).FirstOrDefault();
        DpBirthday.SelectedDate = student.DateBirth.HasValue
            ? new DateTimeOffset(student.DateBirth.Value.ToDateTime(TimeOnly.MinValue))
            : null;

        CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
    }

    private void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        User.Name = TxtFirstName.Text;
        User.Fname = TxtLastName.Text;
        User.Patronumic = TxtPatronymic.Text;
        User.DateBirth = DateOnly.FromDateTime(DpBirthday.SelectedDate.Value.DateTime);
        User.IdGroup = ((Group)CmbxGroup.SelectedItem).IdGroup;
        Close(true); // return true = saved
    }

    private void BtnCancel_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false); // return false = cancelled
    }

    private void CmbxGroup_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
    }
}
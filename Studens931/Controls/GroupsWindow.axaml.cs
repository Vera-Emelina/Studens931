using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using System.Linq;
using Studens931.Data;

namespace Studens931;

public partial class GroupsWindow : Window
{
    public Group Group { get; private set; }

    public GroupsWindow()
    {
        InitializeComponent();
        Group = new Group();
        CmbxSpecialty.ItemsSource = ConnectionClass.connect.Specialities.ToList();
    }
    public GroupsWindow(Group group)
    {

        InitializeComponent();
        Group = group;
        TxtNumber.Text = group.Number;
        CmbxSpecialty.ItemsSource = ConnectionClass.connect.Specialities.ToList();
        if (group.IdSpeciality.HasValue)
        {
            CmbxSpecialty.SelectedItem = ConnectionClass.connect.Specialities
                .FirstOrDefault(s => s.IdSpeciality == group.IdSpeciality.Value);
        }
    }

    private void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Group.Number = TxtNumber.Text;
        if (CmbxSpecialty.SelectedItem is Speciality selected)
        {
            Group.IdSpeciality = selected.IdSpeciality;
        }
        Close(true);
    }

    private void BtnCancel_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false);
    }
}
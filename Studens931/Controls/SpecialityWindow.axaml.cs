using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Xml.Linq;
using Studens931.Data;
using Studens931.Classes;


namespace Studens931;

public partial class SpecialityWindow : Window
{
    public Speciality Speciality { get; private set; }
    public SpecialityWindow()
    {
        InitializeComponent();
        Speciality = new Speciality();
    }
    public SpecialityWindow(Speciality specialty)
    {
        InitializeComponent();
        Speciality = specialty;
    }

    private void BtnSave_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Speciality.NameSpeciality = TxtName.Text;
        Close(true);
    }

    private void BtnCancel_Click(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Close(false);
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using Studens931.Data;
using System;
using System.Linq;

namespace Studens931;

public partial class RegistPage : Window
{
   
    Data.User user;
    Data.Login login;

   
    public RegistPage(Data.User _user, Data.Login _login)
    {
        InitializeComponent();
        user = _user;
        login = _login;
        this.DataContext = user;
        CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList();
    }

    private void BtnAdd_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
        login.LoginName = TxtLogin.Text;
        login.Password = TxtPassword.Text;
        ConnectionClass.connect.Logins.Add(login);
        ConnectionClass.connect.SaveChanges();


        user.Fname = TxtSurname.Text;
        user.Name = TxtName.Text;
        user.Patronumic = TxtPatronumic.Text;
        user.DateBirth = DateOnly.FromDateTime(DpBirthday.SelectedDate.Value.DateTime);
        user.IdGroup = ((Group)CmbxGroup.SelectedItem).IdGroup;
        


        user.IdLogPass = login.IdLogins;
        ConnectionClass.connect.Users.Add(user);
        ConnectionClass.connect.SaveChanges();
        var window = new AuthPage();
        window.Show();
        Close();
    }

    private void BtnAddImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

    }



    private void CmbxGroup_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var g = CmbxGroup.SelectedItem as Group;
        if (g != null)
        {
            TxtSpec.Text = ConnectionClass.connect.Specialities.Where(z => z.IdSpeciality == g.IdSpeciality).FirstOrDefault().NameSpeciality;
        }
    }

    private void BtnBack_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var window = new AuthPage();
        window.Show();
        Close();
    }
}
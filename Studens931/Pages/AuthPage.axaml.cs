using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Studens931.Classes;
using Studens931.Data;
using System.Linq;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Threading.Tasks;

namespace Studens931;

public partial class AuthPage : Window
{
    public AuthPage()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var login = TxtLogin.Text;
        var password = TxtPassword.Text;

        var user = ConnectionClass.connect.Logins.Where(d => d.LoginName == login && d.Password == password).FirstOrDefault();
        if (user != null)
        {
            var home = new HomePage();
            home.Show();
            this.Close();
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Неверный логин или пароль", ButtonEnum.Ok);
            box.ShowAsync();
            
        }
    }

    private void TextBlock_PointerPressed(object? sender, Avalonia.Input.PointerPressedEventArgs e)
    {
        var reg = new RegistPage(new User(), new Login());
        reg.Show();
        Close();
    }




}

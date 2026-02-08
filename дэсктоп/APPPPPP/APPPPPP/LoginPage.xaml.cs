using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace APPPPPP
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Window
    {
        ApiClient _client = new ApiClient();
        public LoginPage()
        {
            InitializeComponent();

            

        }
        public async void LoginButtonClick(object sender, RoutedEventArgs e)
        {
            string login  = loginBox.Text;
            string password = PasswordBox.Password;
            bool log = await _client.GetLogin(login, password);
            if (log == true) { await _client.GetRoleOnID(); var mainWindow = new MainWindow(); mainWindow.Show(); this.Close(); }
            else { MessageBox.Show("неверный логин или пароль"); }
        }

    }
}

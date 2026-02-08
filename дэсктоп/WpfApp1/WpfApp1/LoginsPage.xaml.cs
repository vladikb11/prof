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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для LoginsPage.xaml
    /// </summary>
    public partial class LoginsPage : Window
    {
        ApiClient apiClient = new ApiClient();

        public LoginsPage()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text;
            string password = PasswordBox.Password;
            bool code = await apiClient.loginz(login, password);
            bool role = await apiClient.GetRoleNameForId();
            if (code == true) { MainWindow mainWindow = new MainWindow(); mainWindow.Show(); this.Close(); }
            else { MessageBox.Show("неверный логин или пароль"); }
        }
            


    }
}

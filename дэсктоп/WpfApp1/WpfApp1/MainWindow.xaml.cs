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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            NameTextBlok.Text = $"{Modell1.UserSession.LastName} {Modell1.UserSession.Name[0]}.{Modell1.UserSession.Patronimic[0]}";
            RoleTextBlok.Text = $"{Modell1.UserSession.RoleName}";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            mainFrame1.Navigate( new MachinePage() );
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (admButton != null) {
                admButton.ContextMenu.IsOpen = true;

            }
        }
    }
}

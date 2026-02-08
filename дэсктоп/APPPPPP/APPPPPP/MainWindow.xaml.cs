using APPPPPP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace APPPPPP
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public bool _isSidebarCollapsed = false;

        public MainWindow()
        {
            InitializeComponent();
            LoadUserInfo();

            PopupUserName.Text = UserNameText.Text;
            PopupUserRole.Text = UserSession.RoleName;
            PopupFullName.Text = $"{UserSession.LastName} {UserSession.Name} {UserSession.Patronimic}";
            PopupRole.Text = UserSession.RoleName;
            UserRoleText.Text = UserSession.RoleName;
            LoadUserInfo();
            LoadDashboardPage();
        }

        private void LoadUserInfo()
        {
            UserNameText.Text = $"{UserSession.LastName} {UserSession.Name?[0]}.{UserSession.Patronimic?[0]}.";
        }

        private void ToggleSidebarBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleSidebar();
        }

        private void CollapseBtn_Click(object sender, RoutedEventArgs e)
        {
            ToggleSidebar();
        }

        private void ToggleSidebar()
        {
            if (_isSidebarCollapsed)
            {
                ExpandSidebar();
            }
            else
            {
                CollapseSidebar();
            }
            _isSidebarCollapsed = !_isSidebarCollapsed;
        }

        private void CollapseSidebar()
        {
            SidebarColumn.Width = new GridLength(60);

            foreach (var child in SidebarPanel.Children)
            {
                if (child is Button button && button.Name != "CollapseBtn")
                {
                    var textBlock = button.Content as string;
                    if (!string.IsNullOrEmpty(textBlock))
                    {
                        button.Tag = textBlock;
                        var emoji = GetEmojiFromText(textBlock);
                        button.Content = emoji;
                        button.Padding = new Thickness(10, 15, 10, 15);
                        button.HorizontalContentAlignment = HorizontalAlignment.Center;
                        button.ToolTip = textBlock;
                    }
                }
            }

            CollapseBtn.Content = "»";

            LogoText.Visibility = Visibility.Collapsed;
        }

        private void ExpandSidebar()
        {
            SidebarColumn.Width = new GridLength(250);

            foreach (var child in SidebarPanel.Children)
            {
                if (child is Button button && button.Name != "CollapseBtn")
                {
                    if (button.Tag != null)
                    {
                        button.Content = button.Tag.ToString();
                        button.Padding = new Thickness(20, 15, 20, 15);
                        button.HorizontalContentAlignment = HorizontalAlignment.Left;
                        button.ToolTip = null;
                        button.Tag = null;
                    }
                }
            }

            CollapseBtn.Content = "«";

            LogoText.Visibility = Visibility.Visible;
        }

        private string GetEmojiFromText(string text)
        {
            if (text.Length > 0)
            {
                var firstChar = text[0];
                if (char.IsSurrogatePair(text, 0))
                {
                    return text.Substring(0, 2);
                }
                return text.Substring(0, 1);
            }
            return text;
        }


        private void LoadDashboardPage()
        {
            PageTitleText.Text = "Главная";
            MainFrame1.Navigate(new DashBoardPage());
        }

        private void DashboardBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboardPage();
        }

        private void MonitorBtn_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Монитор ТА";
            MainFrame1.Navigate(new MachinesPage());
        }

        private void ReportBtn_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Отчеты";
            if (ReportButton.ContextMenu != null)
            {
                ReportButton.ContextMenu.PlacementTarget = ReportButton;
                ReportButton.ContextMenu.Placement = PlacementMode.Bottom;
                ReportButton.ContextMenu.IsOpen = true;
            }
        }

        private void AdminsButton_Click(object sender, RoutedEventArgs e)
        {
            PageTitleText.Text = "Администрирование";
            if (Admins.ContextMenu != null)
            {
                Admins.ContextMenu.PlacementTarget = Admins;
                Admins.ContextMenu.Placement = PlacementMode.Bottom;
                Admins.ContextMenu.IsOpen = true;
            }
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = !ProfilePopup.IsOpen;
        }

        private void SettingsBtn_Click(object sender, RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;
            MessageBox.Show("хех", "Настройки");
        }

        private void ChangePasswordBtn_Click(object sender, RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;
            MessageBox.Show("ой", "Смена пароля");
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            ProfilePopup.IsOpen = false;

            var result = MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                UserSession.Id = 0;
                UserSession.Name = null;
                UserSession.LastName = null;
                UserSession.Patronimic = null;
                UserSession.RoleID = 0;

                var signInWindow = new LoginPage();
                signInWindow.Show();
                this.Close();
            }
        }
    }
}

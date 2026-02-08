using APPPPPP;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace APPPPPP
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public void OnStartUp(object sender, EventArgs e)
        {
            LoginPage maisn = new LoginPage();
            maisn.Show();
            MainWindow main = new MainWindow();
            main.Close();
        }

    }
}

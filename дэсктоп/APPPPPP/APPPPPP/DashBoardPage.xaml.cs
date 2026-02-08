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
    /// Логика взаимодействия для DashBoardPage.xaml
    /// </summary>
    public partial class DashBoardPage 
    {
        public DashBoardPage()
        {
            InitializeComponent();
        }
        public void Button1_click(object sender, RoutedEventArgs e)
        {
            asd.Background = (Brush)new BrushConverter().ConvertFrom("#FF388EED");
            asd.Foreground = new SolidColorBrush(Colors.White);
            asdq.Background = new SolidColorBrush(Colors.White);
            asdq.Foreground = new SolidColorBrush(Colors.Black);
        }
        public void Button_click(object sender, RoutedEventArgs e)
        {
            asdq.Background = (Brush)new BrushConverter().ConvertFrom("#FF388EED");
            asdq.Foreground = new SolidColorBrush(Colors.White);
            asd.Background = new SolidColorBrush(Colors.White);
            asd.Foreground = new SolidColorBrush(Colors.Black);
        }
    }
}

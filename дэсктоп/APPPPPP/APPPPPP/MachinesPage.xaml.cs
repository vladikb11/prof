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
    /// Логика взаимодействия для MachinesPage.xaml
    /// </summary>
    public partial class MachinesPage 
    {
        private List<VendingMachine> _machine;
        ApiClient _client = new ApiClient();
        public MachinesPage()
        {
            InitializeComponent();
            Dat.SelectionChanged += MachinesDataGrid_SelectionChanged;
            ShowMachines();
        }
        private async void MachinesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Dat.SelectedItem is VendingMachine selectedMachine)
            {
                var a = await _client.GetMachines();
                var b = a?.FirstOrDefault(m => m.Id == selectedMachine.Id);
                MessageBox.Show($"{a}");
            }
        }
        public async Task ShowMachines()
        {
            _machine = await _client.GetMachines();
            Dat.ItemsSource = _machine;
        }


    }
}

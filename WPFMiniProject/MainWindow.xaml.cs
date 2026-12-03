using DemoLibrary;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFMiniProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, ISaveAddress
    {
        BindingList<AddressModel> addresses = new();

        public MainWindow()
        {
            InitializeComponent();

            addresesList.ItemsSource = addresses;
            
        }

        private void savePersonButton_Click(object sender, RoutedEventArgs e)
        {
            PersonModel person = new PersonModel
            {
                FirstName = firstNameText.Text,
                LastName = lastNameText.Text,
                IsActive = isActiveToggle.IsChecked ?? false,
                Addresses = addresses.ToList()
            };
        }

        private void addAddressButton_Click(object sender, RoutedEventArgs e)
        {
            AddressEntry entry = new AddressEntry(this);

            entry.Show();
        }

        public void AddNewAddressComplete(AddressModel address)
        {

        }

        public void SaveAddress(AddressModel address)
        {
            addresses.Add(address);
        }
    }
}
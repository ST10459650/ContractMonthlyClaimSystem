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

namespace ContractMonthlyClaimSystem.Views
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnCancelLogin_Click(object sender, RoutedEventArgs e)  //this is behind-code for the cancel button which enables the the long in window to close.
        {
            this.Close();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e) //this is the lgic that will in Part2 allow the user to access the app.
        {

            // It is a Prototype so for now it just confirmss that the button has been clicked.

            MessageBox.Show("Prototype: Login clicked. Proceeding to the UI prototype (no auth).", "Prototype Login", MessageBoxButton.OK, MessageBoxImage.Information);

            var main = new MainWindow();
            main.Show();
            
        }
    }
}

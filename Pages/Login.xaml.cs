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

namespace pract_15.Pages
{
    public partial class Login : Page
    {
        private const string CorrectPin = "1234";

        public Login()
        {
            InitializeComponent();
        }

        private void PinCodeBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            PinErrorBorder.Visibility = Visibility.Collapsed;
        }

        private void ManagerLoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredPin = PinCodeBox.Password;

            PinErrorBorder.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(enteredPin))
            {
                PinErrorText.Text = "Введите код";
                PinErrorBorder.Visibility = Visibility.Visible;
                PinCodeBox.Focus();
                return;
            }

            if (enteredPin.Length != 4)
            {
                PinErrorText.Text = "Код должен содержать 4 цифры";
                PinErrorBorder.Visibility = Visibility.Visible;
                PinCodeBox.Focus();
                return;
            }

            foreach (char c in enteredPin)
            {
                if (!char.IsDigit(c))
                {
                    PinErrorText.Text = "Код должен содержать только цифры";
                    PinErrorBorder.Visibility = Visibility.Visible;
                    PinCodeBox.Focus();
                    return;
                }
            }

            if (enteredPin == CorrectPin)
            {
                NavigationService.Navigate(new ManagerAdminWho());
            }
            else
            {
                PinErrorText.Text = "Неверный код";
                PinErrorBorder.Visibility = Visibility.Visible;
                PinCodeBox.Clear();
                PinCodeBox.Focus();
            }
        }

        private void UserLoginButton_Click(object sender, RoutedEventArgs e)
        {
            PinErrorBorder.Visibility = Visibility.Collapsed;
            NavigationService.Navigate(new User());
        }
    }
}
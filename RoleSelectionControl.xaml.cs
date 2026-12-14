using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BusStationApp.Services;

namespace BusStationApp.Views
{
    public partial class RoleSelectionControl : UserControl
    {
        public event Action? UserSelected;
        public event Action? AdminAuthenticated;

        public RoleSelectionControl()
        {
            InitializeComponent();
        }

        private void OnUserRoleClick(object sender, RoutedEventArgs e)
        {
            UserSelected?.Invoke();
        }

        private void OnShowAdminLoginClick(object sender, RoutedEventArgs e)
        {
            RoleChoicePanel.Visibility = Visibility.Collapsed;
            AdminLoginPanel.Visibility = Visibility.Visible;
            TxtLoginError.Visibility = Visibility.Collapsed;
            TxtLogin.Text = string.Empty;
            TxtPassword.Password = string.Empty;
            TxtLogin.Focus();
        }

        private void OnBackToRolesClick(object sender, RoutedEventArgs e)
        {
            AdminLoginPanel.Visibility = Visibility.Collapsed;
            RoleChoicePanel.Visibility = Visibility.Visible;
            TxtLoginError.Visibility = Visibility.Collapsed;
        }

        private void OnPasswordKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TryAdminLogin();
            }
        }

        private void OnAdminLoginSubmitClick(object sender, RoutedEventArgs e)
        {
            TryAdminLogin();
        }

        private void TryAdminLogin()
        {
            if (TicketService.ValidateAdmin(TxtLogin.Text, TxtPassword.Password))
            {
                TxtLoginError.Visibility = Visibility.Collapsed;
                AdminAuthenticated?.Invoke();
            }
            else
            {
                TxtLoginError.Text = "Неверный логин или пароль.";
                TxtLoginError.Visibility = Visibility.Visible;
                TxtPassword.Password = string.Empty;
                TxtPassword.Focus();
            }
        }

        private void OnCloseAppClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
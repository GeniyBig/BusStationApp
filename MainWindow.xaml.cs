using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Effects;
using BusStationApp.Models;
using BusStationApp.Services;
using BusStationApp.Views;

namespace BusStationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowRoleSelection();
        }

        // ================= ПЕРЕКЛЮЧЕНИЕ ОСНОВНЫХ ЭКРАНОВ =================

        private void HideAllScreens()
        {
            RoleSelectionContainer.Visibility = Visibility.Collapsed;
            AdminScreenContainer.Visibility = Visibility.Collapsed;
            SearchScreenView.Visibility = Visibility.Collapsed;
            PurchasedScreenContainer.Visibility = Visibility.Collapsed;
        }

        private void ShowRoleSelection()
        {
            CloseModal();
            HideAllScreens();

            var roleControl = new RoleSelectionControl();
            roleControl.UserSelected += ShowUserSearchScreen;
            roleControl.AdminAuthenticated += ShowAdminScreen;

            RoleSelectionContainer.Content = roleControl;
            RoleSelectionContainer.Visibility = Visibility.Visible;
            this.Title = "Автовокзал — Выбор роли";
        }

        private void ShowAdminScreen()
        {
            CloseModal();
            HideAllScreens();

            var adminControl = new AdminPanelControl();
            adminControl.GoToUserModeRequested += ShowUserSearchScreen;
            adminControl.SwitchRoleRequested += ShowRoleSelection;

            AdminScreenContainer.Content = adminControl;
            AdminScreenContainer.Visibility = Visibility.Visible;
            this.Title = "Автовокзал — Администратор";
        }

        private void ShowUserSearchScreen()
        {
            CloseModal();
            HideAllScreens();

            // Обновляем подсказки городов и сбрасываем фильтры, чтобы сразу увидеть новые билеты
            ComboFrom.Text = string.Empty;
            ComboTo.Text = string.Empty;
            InitCitySuggestions();
            PerformSearch();

            SearchScreenView.Visibility = Visibility.Visible;
            this.Title = $"Автовокзал [Рейсов в базе: {TicketService.AllRoutes.Count}]";
        }

        // ================= ПОИСК И ПОДСКАЗКИ ПОЛЬЗОВАТЕЛЯ =================

        private void InitCitySuggestions()
        {
            ComboFrom.ItemsSource = new List<string>(TicketService.AvailableCities);
            ComboTo.ItemsSource = new List<string>(TicketService.AvailableCities);
        }

        private void OnCityKeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Up || e.Key == Key.Down || e.Key == Key.Enter || e.Key == Key.Escape || e.Key == Key.Tab)
                return;

            if (sender is ComboBox cb)
            {
                string text = cb.Text.Trim();

                var filtered = TicketService.AvailableCities
                    .Where(c => c.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                cb.ItemsSource = filtered;
                cb.IsDropDownOpen = true;

                if (cb.Template.FindName("PART_EditableTextBox", cb) is TextBox tb)
                {
                    tb.CaretIndex = tb.Text.Length;
                }
            }
        }

        private void OnSearchClick(object sender, RoutedEventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            string from = ComboFrom.Text;
            string to = ComboTo.Text;

            var results = TicketService.SearchRoutes(from, to);
            TicketsList.ItemsSource = null;
            TicketsList.ItemsSource = results;

            if (results.Count == 0)
            {
                EmptyStateBorder.Visibility = Visibility.Visible;
                TicketsList.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyStateBorder.Visibility = Visibility.Collapsed;
                TicketsList.Visibility = Visibility.Visible;
            }
        }

        private void OnCloseAppClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void OnBackToRoleSelectionClick(object sender, RoutedEventArgs e)
        {
            ShowRoleSelection();
        }

        // Переход на экран купленных билетов
        private void OnOpenPurchasedTicketsClick(object sender, RoutedEventArgs e)
        {
            HideAllScreens();

            var purchasedControl = new PurchasedTicketsControl();
            purchasedControl.BackToSearchRequested += ShowUserSearchScreen;

            PurchasedScreenContainer.Content = purchasedControl;
            PurchasedScreenContainer.Visibility = Visibility.Visible;
        }

        // ================= МОДАЛЬНОЕ ОКНО ПОКУПКИ И ВЫБОРА МЕСТ =================

        private void OnBuyTicketClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is RouteInfo selectedRoute)
            {
                OpenBuyTicketModal(selectedRoute);
            }
        }

        private void OpenBuyTicketModal(RouteInfo route, List<int>? preselectedSeats = null)
        {
            var buyControl = new BuyTicketControl(route, preselectedSeats);

            buyControl.CloseRequested += CloseModal;

            buyControl.PurchaseCompleted += () =>
            {
                CloseModal();
                PerformSearch();
            };

            buyControl.SelectSeatsRequested += (r, currentSeats) =>
            {
                var seatsControl = new SeatSelectionControl(r, currentSeats);

                seatsControl.BackRequested += () =>
                {
                    ShowModal(buyControl);
                };

                seatsControl.DoneRequested += (chosenSeats) =>
                {
                    buyControl.UpdateSeats(chosenSeats);
                    ShowModal(buyControl);
                };

                ShowModal(seatsControl);
            };

            ShowModal(buyControl);
        }

        public void ShowModal(UIElement element)
        {
            ModalContainer.Content = element;
            ModalOverlay.Visibility = Visibility.Visible;
            MainContentLayer.Effect = new BlurEffect { Radius = 15 };
        }

        public void CloseModal()
        {
            ModalContainer.Content = null;
            ModalOverlay.Visibility = Visibility.Collapsed;
            MainContentLayer.Effect = null;
        }
    }
}
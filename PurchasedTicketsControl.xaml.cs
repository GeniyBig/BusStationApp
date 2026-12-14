using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BusStationApp.Services;

namespace BusStationApp.Views
{
    public partial class PurchasedTicketsControl : UserControl
    {
        public event Action? BackToSearchRequested;

        public PurchasedTicketsControl()
        {
            InitializeComponent();
            LoadPurchasedData();
        }

        public void LoadPurchasedData()
        {
            var tickets = TicketService.PurchasedTickets;
            PurchasedList.ItemsSource = null;
            PurchasedList.ItemsSource = tickets;

            decimal grandTotal = tickets.Sum(t => t.TotalPrice);
            TxtGrandTotal.Text = $"{grandTotal:N0} ₽";

            if (tickets.Count == 0)
            {
                EmptyPurchasedBorder.Visibility = Visibility.Visible;
                PurchasedList.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyPurchasedBorder.Visibility = Visibility.Collapsed;
                PurchasedList.Visibility = Visibility.Visible;
            }
        }

        private void OnBackToSearchClick(object sender, RoutedEventArgs e)
        {
            BackToSearchRequested?.Invoke();
        }

        private void OnCloseAppClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
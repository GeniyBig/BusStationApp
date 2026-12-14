using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BusStationApp.Models;
using BusStationApp.Services;

namespace BusStationApp.Views
{
    public partial class BuyTicketControl : UserControl
    {
        private readonly RouteInfo _route;

        // Список выбранных вручную мест (пустой, если пользователь не нажимал выбор в салоне)
        public List<int> SelectedSeats { get; private set; } = new();

        // События для связи с главным окном:
        public event Action? CloseRequested;
        public event Action<RouteInfo, List<int>>? SelectSeatsRequested;
        public event Action? PurchaseCompleted;

        public BuyTicketControl(RouteInfo route, List<int>? alreadySelectedSeats = null)
        {
            InitializeComponent();
            _route = route;

            // Заполняем текстовые поля данными рейса
            TxtRouteTitle.Text = _route.RouteTitle;
            TxtTimeInfo.Text = _route.TimeInfo;
            TxtCarrier.Text = _route.CarrierDisplay;

            // По умолчанию выбираем сегодняшнюю дату
            DatePickerTravel.SelectedDate = DateTime.Today;

            // Если места уже передавались (при возврате из схемы автобуса)
            if (alreadySelectedSeats != null && alreadySelectedSeats.Count > 0)
            {
                UpdateSeats(alreadySelectedSeats);
            }
            else
            {
                UpdateDisplayInfo();
            }
        }

        // Обновление выбранных мест
        public void UpdateSeats(List<int> seats)
        {
            SelectedSeats = new List<int>(seats);
            UpdateDisplayInfo();
        }

        private void UpdateDisplayInfo()
        {
            int seatCount = SelectedSeats.Count > 0 ? SelectedSeats.Count : 1;
            decimal total = seatCount * _route.Price;
            TxtTotalPrice.Text = $"{total:N0} ₽";

            if (SelectedSeats.Count > 0)
            {
                TxtTicketCount.Text = SelectedSeats.Count.ToString();
                TxtSeatsSummary.Text = $"Выбраны места: {string.Join(", ", SelectedSeats)}";
            }
            else
            {
                TxtTicketCount.Text = "1";
                TxtSeatsSummary.Text = "Место: выберется автоматически";
            }
        }

        // Кнопка "Вернуться"
        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            CloseRequested?.Invoke();
        }

        // Кнопка "Выбрать в салоне" -> перенесет в окно 3
        private void OnSelectSeatsClick(object sender, RoutedEventArgs e)
        {
            SelectSeatsRequested?.Invoke(_route, SelectedSeats);
        }

        // Кнопка "Купить"
        private void OnFinalBuyClick(object sender, RoutedEventArgs e)
        {
            DateTime chosenDate = DatePickerTravel.SelectedDate ?? DateTime.Today;

            // Если места не выбирались вручную — подбираем свободное случайное место
            List<int> finalSeats = new List<int>(SelectedSeats);
            if (finalSeats.Count == 0)
            {
                var freeSeats = Enumerable.Range(1, _route.TotalSeats)
                    .Where(s => !_route.TakenSeats.Contains(s))
                    .ToList();

                if (freeSeats.Count == 0)
                {
                    MessageBox.Show("На этот рейс все места уже заняты!", "Нет мест", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var rnd = new Random();
                int autoSeat = freeSeats[rnd.Next(freeSeats.Count)];
                finalSeats.Add(autoSeat);
            }

            // Добавляем билет в список купленных
            TicketService.AddPurchasedTicket(_route, chosenDate, finalSeats);

            // Закрываем окно и возвращаемся в главное меню
            PurchaseCompleted?.Invoke();
        }
    }
}
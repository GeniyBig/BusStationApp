using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BusStationApp.Models;

namespace BusStationApp.Views
{
    public partial class SeatSelectionControl : UserControl
    {
        private readonly RouteInfo _route;
        private readonly List<int> _selectedSeats = new();

        private readonly Brush _brushFree = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));     // Синий
        private readonly Brush _brushSelected = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#16A34A")); // Зеленый
        private readonly Brush _brushTaken = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#52525B"));    // Серый

        public event Action? BackRequested;
        public event Action<List<int>>? DoneRequested;

        public SeatSelectionControl(RouteInfo route, List<int>? alreadySelected = null)
        {
            InitializeComponent();
            _route = route;

            if (alreadySelected != null)
            {
                _selectedSeats = new List<int>(alreadySelected);
            }

            BuildBusLayout();
            UpdateCounter();
        }

        private void BuildBusLayout()
        {
            BusSeatsPanel.Children.Clear();

            int totalSeats = _route.TotalSeats > 0 ? _route.TotalSeats : 24;
            int rows = (int)Math.Ceiling(totalSeats / 4.0);
            int currentSeatNum = 1;

            for (int r = 0; r < rows; r++)
            {
                var rowPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 3, 0, 3)
                };

                // Левая пара сидений
                for (int col = 0; col < 2; col++)
                {
                    if (currentSeatNum <= totalSeats)
                    {
                        rowPanel.Children.Add(CreateSeatButton(currentSeatNum));
                        currentSeatNum++;
                    }
                }

                // Проход
                var aisle = new Border { Width = 20 };
                rowPanel.Children.Add(aisle);

                // Правая пара сидений
                for (int col = 0; col < 2; col++)
                {
                    if (currentSeatNum <= totalSeats)
                    {
                        rowPanel.Children.Add(CreateSeatButton(currentSeatNum));
                        currentSeatNum++;
                    }
                }

                BusSeatsPanel.Children.Add(rowPanel);
            }
        }

        private Button CreateSeatButton(int seatNumber)
        {
            bool isTaken = _route.TakenSeats.Contains(seatNumber);
            bool isSelected = _selectedSeats.Contains(seatNumber);

            var btn = new Button
            {
                Content = seatNumber.ToString(),
                Width = 34,
                Height = 34,
                Margin = new Thickness(3),
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Tag = seatNumber,
                Cursor = isTaken ? System.Windows.Input.Cursors.Arrow : System.Windows.Input.Cursors.Hand
            };

            var style = new Style(typeof(Border));
            style.Setters.Add(new Setter(Border.CornerRadiusProperty, new CornerRadius(7)));
            btn.Resources.Add(typeof(Border), style);

            if (isTaken)
            {
                btn.Background = _brushTaken;
                btn.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#A1A1AA"));
                btn.IsEnabled = false;
            }
            else if (isSelected)
            {
                btn.Background = _brushSelected;
                btn.Foreground = Brushes.White;
            }
            else
            {
                btn.Background = _brushFree;
                btn.Foreground = Brushes.White;
            }

            btn.Click += OnSeatClick;
            return btn;
        }

        private void OnSeatClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is int seatNum)
            {
                if (_selectedSeats.Contains(seatNum))
                {
                    _selectedSeats.Remove(seatNum);
                    btn.Background = _brushFree;
                }
                else
                {
                    _selectedSeats.Add(seatNum);
                    btn.Background = _brushSelected;
                }

                UpdateCounter();
            }
        }

        private void UpdateCounter()
        {
            TxtSelectedCount.Text = $"Выбрано мест: {_selectedSeats.Count}";
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke();
        }

        private void OnDoneClick(object sender, RoutedEventArgs e)
        {
            DoneRequested?.Invoke(_selectedSeats.OrderBy(s => s).ToList());
        }
    }
}
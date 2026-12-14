using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using BusStationApp.Models;
using BusStationApp.Services;

namespace BusStationApp.Views
{
    public partial class AdminPanelControl : UserControl
    {
        public event Action? GoToUserModeRequested;
        public event Action? SwitchRoleRequested;

        private bool _isFormattingTime;

        private readonly Brush _brushDurationNormal = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#60A5FA"));
        private readonly Brush _brushDurationError = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));

        public AdminPanelControl()
        {
            InitializeComponent();
            RecalculateDuration();
            RefreshRoutesList();
        }

        // ================= МАСКА ВВОДА ВРЕМЕНИ (ЧЧ:ММ) =================

        // Запрещаем ввод любых символов, кроме цифр
        private void OnTimePreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        // Запрещаем пробел
        private void OnTimePreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        // Запрещаем вставку из буфера текста с буквами
        private void OnTimePasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pasted = (string)e.DataObject.GetData(typeof(string));
                if (string.IsNullOrEmpty(pasted) || !pasted.All(c => char.IsDigit(c) || c == ':'))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // ================= ФИЛЬТР ТОЛЬКО ЦИФР (ДЛЯ КОЛ-ВА МЕСТ) =================

        private void OnDigitsOnlyPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }

        private void OnDigitsOnlyPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }

        private void OnDigitsOnlyPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pasted = (string)e.DataObject.GetData(typeof(string));
                if (string.IsNullOrEmpty(pasted) || !pasted.All(char.IsDigit))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // ================= ФИЛЬТР ДЛЯ ГОРОДОВ (ТОЛЬКО БУКВЫ, ПРОБЕЛ И ДЕФИС) =================

        private static bool IsValidCityChar(char c)
        {
            return char.IsLetter(c) || c == ' ' || c == '-';
        }

        private void OnCityPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(IsValidCityChar);
        }

        private void OnCityPasting(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(string)))
            {
                string pasted = (string)e.DataObject.GetData(typeof(string));
                if (string.IsNullOrEmpty(pasted) || !pasted.All(IsValidCityChar))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        // Автоматическая расстановка двоеточия (1340 -> 13:40) и пересчёт длительности
        private void OnTimeTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isFormattingTime || sender is not TextBox tb)
                return;

            _isFormattingTime = true;
            try
            {
                int caretIndex = tb.CaretIndex;
                int digitsBeforeCaret = 0;

                for (int i = 0; i < Math.Min(caretIndex, tb.Text.Length); i++)
                {
                    if (char.IsDigit(tb.Text[i]))
                        digitsBeforeCaret++;
                }

                // Оставляем максимум 4 цифры
                string digits = new string(tb.Text.Where(char.IsDigit).Take(4).ToArray());

                string formatted = digits.Length > 2
                    ? $"{digits.Substring(0, 2)}:{digits.Substring(2)}"
                    : digits;

                if (tb.Text != formatted)
                {
                    tb.Text = formatted;
                    int newCaret = digitsBeforeCaret > 2 ? digitsBeforeCaret + 1 : digitsBeforeCaret;
                    tb.CaretIndex = Math.Min(newCaret, formatted.Length);
                }
            }
            finally
            {
                _isFormattingTime = false;
            }

            RecalculateDuration();
        }

        // ================= АВТОРАСЧЁТ ВРЕМЕНИ В ПУТИ =================

        private static bool TryParseTime(string text, out TimeSpan time)
        {
            // Строго проверяет формат 00:00 — 23:59
            return TimeSpan.TryParseExact(text.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out time);
        }

        private void RecalculateDuration()
        {
            // Защита от срабатывания во время начальной загрузки XAML
            if (TxtDepartureTime == null || TxtArrivalTime == null || TxtDuration == null)
                return;

            string depText = TxtDepartureTime.Text.Trim();
            string arrText = TxtArrivalTime.Text.Trim();

            bool depValid = TryParseTime(depText, out TimeSpan depTime);
            bool arrValid = TryParseTime(arrText, out TimeSpan arrTime);

            if (depValid && arrValid)
            {
                TxtDuration.Text = FormatDuration(depTime, arrTime);
                TxtDuration.Foreground = _brushDurationNormal;
            }
            else if ((depText.Length == 5 && !depValid) || (arrText.Length == 5 && !arrValid))
            {
                TxtDuration.Text = "Некорректное время (00:00–23:59)";
                TxtDuration.Foreground = _brushDurationError;
            }
            else
            {
                TxtDuration.Text = "—";
                TxtDuration.Foreground = _brushDurationNormal;
            }
        }

        private static string FormatDuration(TimeSpan departure, TimeSpan arrival)
        {
            TimeSpan diff = arrival - departure;

            // Если прибытие раньше или равно отправлению — считаем рейс с переходом на следующие сутки
            if (diff <= TimeSpan.Zero)
            {
                diff += TimeSpan.FromHours(24);
            }

            int hours = (int)diff.TotalHours;
            int minutes = diff.Minutes;

            if (hours == 0)
                return $"{minutes} мин.";

            if (minutes == 0)
                return $"{hours} {GetHoursWord(hours)}";

            return $"{hours} ч. {minutes} мин.";
        }

        private static string GetHoursWord(int hours)
        {
            int lastTwo = hours % 100;
            int lastOne = hours % 10;

            if (lastTwo >= 11 && lastTwo <= 14)
                return "часов";
            if (lastOne == 1)
                return "час";
            if (lastOne >= 2 && lastOne <= 4)
                return "часа";
            return "часов";
        }

        // ================= УПРАВЛЕНИЕ РЕЙСАМИ =================

        public void RefreshRoutesList()
        {
            var routes = TicketService.AllRoutes;
            AdminRoutesList.ItemsSource = null;
            AdminRoutesList.ItemsSource = routes;
            TxtRoutesCount.Text = $"Добавленные рейсы ({routes.Count})";

            if (routes.Count == 0)
            {
                EmptyAdminBorder.Visibility = Visibility.Visible;
                AdminRoutesList.Visibility = Visibility.Collapsed;
            }
            else
            {
                EmptyAdminBorder.Visibility = Visibility.Collapsed;
                AdminRoutesList.Visibility = Visibility.Visible;
            }
        }

        private void OnAddRouteClick(object sender, RoutedEventArgs e)
        {
            TxtFormError.Visibility = Visibility.Collapsed;

            string from = TxtFromCity.Text.Trim();
            string to = TxtToCity.Text.Trim();
            string depText = TxtDepartureTime.Text.Trim();
            string arrText = TxtArrivalTime.Text.Trim();
            string carrier = TxtCarrier.Text.Trim();
            string schedule = TxtSchedule.Text.Trim();

            if (string.IsNullOrWhiteSpace(from) ||
                string.IsNullOrWhiteSpace(to) ||
                string.IsNullOrWhiteSpace(carrier))
            {
                ShowFormError("Заполните города отправления, прибытия и перевозчика.");
                return;
            }

            if (!from.Any(char.IsLetter) || !to.Any(char.IsLetter))
            {
                ShowFormError("Названия городов должны содержать буквы.");
                return;
            }

            if (!TryParseTime(depText, out TimeSpan depTime) || !TryParseTime(arrText, out TimeSpan arrTime))
            {
                ShowFormError("Введите корректное время отправления и прибытия в формате ЧЧ:ММ (от 00:00 до 23:59).");
                return;
            }

            string normalizedPrice = TxtPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalizedPrice, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
            {
                ShowFormError("Введите корректную цену (число больше 0).");
                return;
            }

            if (!int.TryParse(TxtTotalSeats.Text.Trim(), out int totalSeats) || totalSeats < 4 || totalSeats > 32)
            {
                ShowFormError("Количество мест должно быть целым числом от 4 до 32.");
                return;
            }

            string duration = FormatDuration(depTime, arrTime);

            TicketService.AddRoute(from, to, depText, arrText, duration, carrier, schedule, price, totalSeats);

            TxtFromCity.Text = string.Empty;
            TxtToCity.Text = string.Empty;
            TxtPrice.Text = string.Empty;
            TxtFromCity.Focus();

            RefreshRoutesList();
        }

        private void OnDeleteRouteClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is RouteInfo route)
            {
                TicketService.RemoveRoute(route);
                RefreshRoutesList();
            }
        }

        private void ShowFormError(string message)
        {
            TxtFormError.Text = message;
            TxtFormError.Visibility = Visibility.Visible;
        }

        private void OnGoToUserModeClick(object sender, RoutedEventArgs e)
        {
            GoToUserModeRequested?.Invoke();
        }

        private void OnSwitchRoleClick(object sender, RoutedEventArgs e)
        {
            SwitchRoleRequested?.Invoke();
        }

        private void OnCloseAppClick(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
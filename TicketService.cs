using System;
using System.Collections.Generic;
using System.Linq;
using BusStationApp.Models;

namespace BusStationApp.Services
{
    public static class TicketService
    {
        // Логин и пароль для входа в панель администратора (можете изменить на любые)
        public const string AdminLogin = "admin";
        public const string AdminPassword = "1234";

        private static int _nextRouteId = 1;
        private static readonly Random _random = new();

        // Все рейсы, добавленные администратором
        public static List<RouteInfo> AllRoutes { get; } = new();

        // Список купленных пользователем билетов
        public static List<BoughtTicket> PurchasedTickets { get; } = new();

        // Уникальные города для подсказок (обновляются автоматически)
        public static List<string> AvailableCities { get; private set; } = new();

        // Проверка логина и пароля администратора
        public static bool ValidateAdmin(string login, string password)
        {
            return login.Trim() == AdminLogin && password == AdminPassword;
        }

        // Добавление нового рейса из панели администратора
        public static void AddRoute(
            string fromCity,
            string toCity,
            string departureTime,
            string arrivalTime,
            string duration,
            string carrier,
            string schedule,
            decimal price,
            int totalSeats)
        {
            // Случайно генерируем несколько занятых мест (чтобы салон не был абсолютно пустым)
            var takenSeats = new HashSet<int>();
            if (totalSeats >= 6)
            {
                int takenCount = _random.Next(2, Math.Min(7, totalSeats / 3) + 1);
                while (takenSeats.Count < takenCount)
                {
                    takenSeats.Add(_random.Next(1, totalSeats + 1));
                }
            }

            var newRoute = new RouteInfo
            {
                Id = _nextRouteId++,
                FromCity = fromCity.Trim(),
                ToCity = toCity.Trim(),
                DepartureTime = departureTime.Trim(),
                ArrivalTime = arrivalTime.Trim(),
                Duration = duration.Trim(),
                Carrier = carrier.Trim(),
                Schedule = string.IsNullOrWhiteSpace(schedule) ? "ежедневно" : schedule.Trim(),
                Price = price,
                TotalSeats = totalSeats,
                TakenSeats = takenSeats.OrderBy(s => s).ToList()
            };

            AllRoutes.Add(newRoute);
            RefreshAvailableCities();
        }

        // Удаление рейса из панели администратора
        public static void RemoveRoute(RouteInfo route)
        {
            AllRoutes.Remove(route);
            RefreshAvailableCities();
        }

        // Пересборка списка уникальных городов для автоподсказок
        public static void RefreshAvailableCities()
        {
            var cities = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var route in AllRoutes)
            {
                if (!string.IsNullOrWhiteSpace(route.FromCity)) cities.Add(route.FromCity.Trim());
                if (!string.IsNullOrWhiteSpace(route.ToCity)) cities.Add(route.ToCity.Trim());
            }

            AvailableCities = cities.OrderBy(c => c).ToList();
        }

        // Поиск маршрутов по городам
        public static List<RouteInfo> SearchRoutes(string fromCity, string toCity)
        {
            var query = AllRoutes.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(fromCity))
            {
                query = query.Where(r => r.FromCity.Trim().Equals(fromCity.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(toCity))
            {
                query = query.Where(r => r.ToCity.Trim().Equals(toCity.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }

        // Фиксация покупки билета
        public static void AddPurchasedTicket(RouteInfo route, DateTime date, List<int> seats)
        {
            PurchasedTickets.Add(new BoughtTicket
            {
                Route = route,
                Date = date,
                Seats = new List<int>(seats)
            });

            foreach (var seat in seats)
            {
                if (!route.TakenSeats.Contains(seat))
                {
                    route.TakenSeats.Add(seat);
                }
            }
        }
    }
}
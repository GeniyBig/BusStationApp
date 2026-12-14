using System;
using System.Collections.Generic;

namespace BusStationApp.Models
{
    public class BoughtTicket
    {
        public RouteInfo Route { get; set; } = null!;
        public DateTime Date { get; set; }
        public List<int> Seats { get; set; } = new();

        public string RouteTitle => Route != null ? $"{Route.FromCity} -> {Route.ToCity}" : "";
        public string TimeInfo => Route != null ? $"{Route.DepartureTime} - {Route.ArrivalTime}   {Route.Duration}" : "";
        public string CarrierDisplay => Route != null ? $"Перевозчик: {Route.Carrier}" : "";
        public string DateDisplay => $"Дата: {Date:dd.MM.yyyy}";
        public string SeatsDisplay => $"Место: {string.Join(", ", Seats)}";
        public string TicketsCountDisplay => $"Кол-во билетов: {Seats.Count}";

        // Итоговая сумма за все места в этом билете
        public decimal TotalPrice => Route != null ? Route.Price * (Seats.Count > 0 ? Seats.Count : 1) : 0;
        public string PriceDisplay => $"{TotalPrice:N0} ₽";
    }
}
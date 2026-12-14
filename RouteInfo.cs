using System.Collections.Generic;

namespace BusStationApp.Models
{
    public class RouteInfo
    {
        public int Id { get; set; }
        public string FromCity { get; set; } = string.Empty;
        public string ToCity { get; set; } = string.Empty;
        public string DepartureTime { get; set; } = string.Empty;
        public string ArrivalTime { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Carrier { get; set; } = string.Empty;
        public string Schedule { get; set; } = "ежедневно";
        public decimal Price { get; set; }
        public int TotalSeats { get; set; } = 24;
        public List<int> TakenSeats { get; set; } = new();

        public string RouteTitle => $"{FromCity} -> {ToCity}";
        public string TimeInfo => $"{DepartureTime} - {ArrivalTime}   {Duration}";
        public string CarrierDisplay => $"Перевозчик: {Carrier}";
        public string ScheduleDisplay => $"Даты: {Schedule}";

        // Отображение цены за 1 место
        public string PriceDisplay => $"{Price:N0} ₽";
    }
}
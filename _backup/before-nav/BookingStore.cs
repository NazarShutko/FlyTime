using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace FlyTime
{
    /// <summary>Одна покупка квитка — зберігається у файлі історії.</summary>
    public sealed class BookingRecord
    {
        public string Code { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public string FromText { get; set; } = "";
        public string ToText { get; set; } = "";
        public string Airline { get; set; } = "";
        public string FlightCode { get; set; } = "";
        public DateTime Departure { get; set; }
        public DateTime Arrival { get; set; }
        public int Passengers { get; set; } = 1;
        public string ClassName { get; set; } = "";
        public string Seats { get; set; } = "";
        public string Baggage { get; set; } = "";
        public string Extras { get; set; } = "";
        public int Total { get; set; }
        public bool Cancelled { get; set; }
        public bool IsReturn { get; set; }

        /// <summary>Статус рахується від поточного часу, тож оновлюється сам.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public BookingStatus Status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (Cancelled) return BookingStatus.Cancelled;
                if (now >= Arrival) return BookingStatus.Completed;
                if (now >= Departure) return BookingStatus.InFlight;
                if (Departure - now <= TimeSpan.FromHours(24)) return BookingStatus.CheckIn;
                return BookingStatus.Planned;
            }
        }

        public string ShortCity(string text)
        {
            int i = text.IndexOf(" (", StringComparison.Ordinal);
            return i > 0 ? text.Substring(0, i) : text;
        }
    }

    public enum BookingStatus { Planned, CheckIn, InFlight, Completed, Cancelled }

    public static class BookingStatusInfo
    {
        public static string Text(BookingStatus s)
        {
            switch (s)
            {
                case BookingStatus.CheckIn: return "Реєстрація";
                case BookingStatus.InFlight: return "В польоті";
                case BookingStatus.Completed: return "Виконано";
                case BookingStatus.Cancelled: return "Скасовано";
                default: return "Заплановано";
            }
        }

        public static Color Color(BookingStatus s)
        {
            switch (s)
            {
                case BookingStatus.CheckIn: return System.Drawing.Color.FromArgb(234, 136, 20);
                case BookingStatus.InFlight: return System.Drawing.Color.FromArgb(124, 58, 237);
                case BookingStatus.Completed: return System.Drawing.Color.FromArgb(22, 163, 74);
                case BookingStatus.Cancelled: return System.Drawing.Color.FromArgb(148, 163, 184);
                default: return System.Drawing.Color.FromArgb(37, 99, 235);
            }
        }
    }

    /// <summary>
    /// Історія покупок: файл %AppData%\FlyTime\bookings.json.
    /// </summary>
    public static class BookingStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        public static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "bookings.json");

        /// <summary>Усі покупки, нові першими.</summary>
        public static List<BookingRecord> Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new List<BookingRecord>();
                List<BookingRecord>? list = JsonSerializer.Deserialize<List<BookingRecord>>(File.ReadAllText(FilePath), Options);
                return (list ?? new List<BookingRecord>()).OrderByDescending(b => b.CreatedAt).ToList();
            }
            catch
            {
                // пошкоджений файл не повинен ламати програму
                return new List<BookingRecord>();
            }
        }

        private static void Save(List<BookingRecord> list)
        {
            string? dir = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(list, Options));
        }

        public static void Add(BookingRecord record)
        {
            List<BookingRecord> list = Load();
            list.Insert(0, record);
            Save(list);
        }

        public static void Cancel(string code)
        {
            List<BookingRecord> list = Load();
            foreach (BookingRecord b in list.Where(b => b.Code == code)) b.Cancelled = true;
            Save(list);
        }

        /// <summary>Запис з даних бронювання (викликається при натисканні «Забронювати»).</summary>
        public static BookingRecord FromBooking(BookingInfo info, string code, IEnumerable<string> extras)
        {
            Flight f = info.Flight;
            BaggageOption bag = info.Baggage ?? BaggageOption.For(info.TravelClass)[0];
            return new BookingRecord
            {
                Code = code,
                CreatedAt = DateTime.Now,
                FromText = info.FromText,
                ToText = info.ToText,
                Airline = f.Airline,
                FlightCode = f.Code,
                Departure = f.DepartureTime,
                Arrival = f.ArrivalTime,
                Passengers = info.Passengers,
                ClassName = Cabin.Get(info.TravelClass).Name,
                Seats = info.SeatsText,
                Baggage = bag.Pieces == 0 ? "без зареєстрованого багажу" : bag.Title,
                Extras = string.Join(", ", extras),
                Total = info.Total,
                IsReturn = info.IsReturnLeg,
            };
        }
    }
}

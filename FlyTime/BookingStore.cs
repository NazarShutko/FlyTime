using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FlyTime
{
    // Одна покупка квитка = зберігається у файлі історії.
    public sealed class BookingRecord
    {
        public string Code { get; set; } = "";
        public string OwnerEmail { get; set; } = "";   // власник бронювання (порожньо = гість)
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

        // Статус рахується від поточного часу, тож оновлюється сам.
        [JsonIgnore]
        public BookingStatus Status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (Cancelled) return BookingStatus.Cancelled;
                // статус, виставлений адміністратором
                switch (FlightStatusStore.Manual(FlightCode, Departure))
                {
                    case FlightState.Cancelled: return BookingStatus.Cancelled;
                    case FlightState.Landed: return BookingStatus.Completed;
                    case FlightState.InFlight: return BookingStatus.InFlight;
                    case FlightState.Preparing:
                    case FlightState.CheckIn:
                    case FlightState.Boarding: return BookingStatus.CheckIn;
                    case FlightState.Scheduled:
                    case FlightState.Delayed: return BookingStatus.Planned;
                }
                if (now >= Arrival) return BookingStatus.Completed;
                if (now >= Departure) return BookingStatus.InFlight;
                if (Departure - now <= TimeSpan.FromHours(24)) return BookingStatus.CheckIn;
                return BookingStatus.Planned;
            }
        }

        // «Київ (KBP)» → «Київ».
        public string ShortCity(string text)
        {
            int i = text.IndexOf(" (", StringComparison.Ordinal);
            return i > 0 ? text.Substring(0, i) : text;
        }
    }

    public enum BookingStatus { Planned, CheckIn, InFlight, Completed, Cancelled }

    public static class BookingStatusInfo
    {
        public static string Text(BookingStatus s) => s switch
        {
            BookingStatus.CheckIn => "Реєстрація",
            BookingStatus.InFlight => "В польоті",
            BookingStatus.Completed => "Виконано",
            BookingStatus.Cancelled => "Скасовано",
            _ => "Заплановано",
        };

        public static Color Color(BookingStatus s) => s switch
        {
            BookingStatus.CheckIn => System.Drawing.Color.FromArgb(234, 136, 20),
            BookingStatus.InFlight => System.Drawing.Color.FromArgb(124, 58, 237),
            BookingStatus.Completed => System.Drawing.Color.FromArgb(22, 163, 74),
            BookingStatus.Cancelled => System.Drawing.Color.FromArgb(148, 163, 184),
            _ => System.Drawing.Color.FromArgb(37, 99, 235),
        };

        // Бронювання ще можна скасувати.
        public static bool CanCancel(BookingStatus s) => s == BookingStatus.Planned || s == BookingStatus.CheckIn;
    }

    // Історія покупок: файл %AppData%\FlyTime\bookings.json.
    public static class BookingStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        private static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "bookings.json");

        // Усі покупки всіх користувачів, нові першими (для адміністратора).
        public static List<BookingRecord> Load() =>
            SafeJson.LoadList<BookingRecord>(FilePath, Options).OrderByDescending(b => b.CreatedAt).ToList();

        // Покупки поточного користувача (гість бачить лише гостьові).
        public static List<BookingRecord> LoadMine()
        {
            string me = UserStore.Current?.Email ?? "";
            return Load().Where(b => b.OwnerEmail.Equals(me, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        private static void Save(List<BookingRecord> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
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

        // Запис з даних бронювання (викликається при натисканні «Забронювати»).
        public static BookingRecord FromBooking(BookingInfo info, string code, IEnumerable<string> extras)
        {
            Flight f = info.Flight;
            BaggageOption bag = info.Baggage ?? BaggageOption.For(info.TravelClass)[0];
            return new BookingRecord
            {
                Code = code,
                OwnerEmail = UserStore.Current?.Email ?? "",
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

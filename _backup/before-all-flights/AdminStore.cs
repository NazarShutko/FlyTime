using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FlyTime
{
    // Рейс, доданий адміністратором. Показується в пошуку разом із тестовими рейсами.
    public sealed class AdminFlight
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string FromCity { get; set; } = "";
        public string ToCity { get; set; } = "";
        public string Airline { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime Departure { get; set; } = DateTime.Today.AddDays(1).AddHours(10);
        public int DurationMinutes { get; set; } = 120;
        public int Stops { get; set; }
        public int Price { get; set; } = 100;
        public bool Cancelled { get; set; }

        public Flight ToFlight() =>
            new Flight(Airline, Code, Stops, Departure.Hour, Departure.Minute, DurationMinutes, Price, Departure.Date);
    }

    // Рейси адміністратора: %AppData%\FlyTime\flights.json.
    public static class FlightStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        private static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "flights.json");

        public static List<AdminFlight> Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new List<AdminFlight>();
                return JsonSerializer.Deserialize<List<AdminFlight>>(File.ReadAllText(FilePath), Options) ?? new List<AdminFlight>();
            }
            catch
            {
                return new List<AdminFlight>();
            }
        }

        public static void Save(List<AdminFlight> list)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(list.OrderBy(f => f.Departure).ToList(), Options));
        }

        // Додати новий або замінити існуючий (за Id).
        public static void Upsert(AdminFlight flight)
        {
            List<AdminFlight> list = Load();
            list.RemoveAll(f => f.Id == flight.Id);
            list.Add(flight);
            Save(list);
        }

        public static void Delete(string id)
        {
            List<AdminFlight> list = Load();
            list.RemoveAll(f => f.Id == id);
            Save(list);
        }

        // Рейси для екрана пошуку (лише активні, на цей маршрут і дату).
        public static IEnumerable<Flight> ForRoute(string from, string to, DateTime date) =>
            Load().Where(f => !f.Cancelled && f.Departure.Date == date.Date &&
                              f.FromCity.Equals(from, StringComparison.OrdinalIgnoreCase) &&
                              f.ToCity.Equals(to, StringComparison.OrdinalIgnoreCase))
                  .Select(f => f.ToFlight());
    }

    // Пароль адміністратора: %AppData%\FlyTime\admin.txt («сіль:хеш»). За замовчуванням = admin.
    public static class AdminAuth
    {
        public const string DefaultPassword = "admin";

        private static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "admin.txt");

        private static string Hash(string salt, string password) =>
            Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password)));

        public static bool Check(string password)
        {
            try
            {
                if (!File.Exists(FilePath)) return password == DefaultPassword;
                string[] parts = File.ReadAllText(FilePath).Trim().Split(':');
                return parts.Length == 2 && Hash(parts[0], password ?? "") == parts[1];
            }
            catch
            {
                return false;
            }
        }

        public static string? SetPassword(string password)
        {
            if ((password ?? "").Length < 4) return "Пароль має містити щонайменше 4 символи";
            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16)).Replace(":", "");
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, salt + ":" + Hash(salt, password!));
            return null;
        }
    }
}

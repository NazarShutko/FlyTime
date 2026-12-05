using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Drawing;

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

        public static List<AdminFlight> Load() => SafeJson.LoadList<AdminFlight>(FilePath, Options);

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

        // ----- рейси розкладу, «видалені» адміністратором (ключі у hidden_flights.json) -----

        private static HashSet<string>? hidden;
        private static DateTime hiddenStamp;

        private static string HiddenPath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "hidden_flights.json");

        public static HashSet<string> Hidden()
        {
            try
            {
                DateTime stamp = File.Exists(HiddenPath) ? File.GetLastWriteTimeUtc(HiddenPath) : DateTime.MinValue;
                if (hidden != null && stamp == hiddenStamp) return hidden;
                hidden = stamp == DateTime.MinValue ? new HashSet<string>()
                    : JsonSerializer.Deserialize<HashSet<string>>(File.ReadAllText(HiddenPath)) ?? new HashSet<string>();
                hiddenStamp = stamp;
                return hidden;
            }
            catch
            {
                return hidden ??= new HashSet<string>();
            }
        }

        public static void Hide(string code, DateTime departure)
        {
            HashSet<string> h = new HashSet<string>(Hidden()) { FlightStatusStore.Key(code, departure) };
            Directory.CreateDirectory(Path.GetDirectoryName(HiddenPath)!);
            File.WriteAllText(HiddenPath, JsonSerializer.Serialize(h, Options));
            hidden = null;
        }

        public static void ClearHidden()
        {
            try { if (File.Exists(HiddenPath)) File.Delete(HiddenPath); } catch { }
            hidden = null;
        }

        // Тестові рейси маршруту без «видалених».
        public static List<Flight> Generated(string from, string to, DateTime date)
        {
            HashSet<string> h = Hidden();
            List<Flight> list = Search.MakeFlights(from, to, date);
            list.RemoveAll(f => h.Contains(FlightStatusStore.Key(f.Code, f.DepartureTime)));
            return list;
        }

        // Рейси для екрана пошуку (лише активні, на цей маршрут і дату).
        public static IEnumerable<Flight> ForRoute(string from, string to, DateTime date) =>
            Load().Where(f => !f.Cancelled && f.Departure.Date == date.Date &&
                              f.FromCity.Equals(from, StringComparison.OrdinalIgnoreCase) &&
                              f.ToCity.Equals(to, StringComparison.OrdinalIgnoreCase))
                  .Select(f => f.ToFlight());
    }

    // Пароль адміністратора: %AppData%\FlyTime\admin.txt («v2:сіль:хеш», PBKDF2). Старий формат «сіль:хеш» (SHA-256)
    // ще читається і при першому вході замінюється. Поки файлу немає, діє пароль за замовчуванням (admin),
    // але програма вимагає його змінити (див. Program.cs).
    public static class AdminAuth
    {
        public const string DefaultPassword = "admin";
        private const string Version = "v2";
        private const int Iterations = 100_000;

        private static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "admin.txt");

        // true, поки пароль не змінено.
        public static bool IsDefault => !File.Exists(FilePath);

        private static string HashLegacy(string salt, string password) =>
            Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password)));

        private static string Hash(string salt, string password) =>
            Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256, 32));

        private static bool Same(string a, string b) =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));

        public static bool Check(string password)
        {
            try
            {
                password ??= "";
                if (!File.Exists(FilePath)) return password == DefaultPassword;
                string[] parts = File.ReadAllText(FilePath).Trim().Split(':');
                if (parts.Length == 3 && parts[0] == Version) return Same(Hash(parts[1], password), parts[2]);
                if (parts.Length == 2 && Same(HashLegacy(parts[0], password), parts[1]))
                {
                    Write(password);   // оновлення старого хеша до PBKDF2
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public static string? SetPassword(string password)
        {
            if ((password ?? "").Length < 6) return "Пароль має містити щонайменше 6 символів";
            if (password == DefaultPassword) return "Пароль не повинен збігатися з паролем за замовчуванням";
            Write(password!);
            return null;
        }

        private static void Write(string password)
        {
            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, Version + ":" + salt + ":" + Hash(salt, password));
        }
    }

    // Статус рейсу. Auto = рахується від часу; решту виставляє адміністратор.
    public enum FlightState { Auto, Scheduled, Preparing, CheckIn, Boarding, Delayed, InFlight, Landed, Cancelled }

    // Статуси, виставлені адміністратором: %AppData%\FlyTime\flightstatus.json
    // Ключ = «номер рейсу|дата і час вильоту», тож працює і для тестових рейсів, і для рейсів адміна.
    public static class FlightStatusStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() },
        };
        private static Dictionary<string, FlightState>? cache;
        private static DateTime cacheStamp;

        private static string FilePath =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime", "flightstatus.json");

        public static readonly FlightState[] All =
        {
            FlightState.Scheduled, FlightState.Preparing, FlightState.CheckIn, FlightState.Boarding,
            FlightState.Delayed, FlightState.InFlight, FlightState.Landed, FlightState.Cancelled,
        };

        public static string Key(string code, DateTime departure) =>
            (code ?? "").Trim().ToUpperInvariant() + "|" + departure.ToString("yyyyMMddHHmm");

        // Усі ручні статуси (кешуються, перечитуються, лише якщо файл змінився).
        public static Dictionary<string, FlightState> LoadAll()
        {
            try
            {
                DateTime stamp = File.Exists(FilePath) ? File.GetLastWriteTimeUtc(FilePath) : DateTime.MinValue;
                if (cache != null && stamp == cacheStamp) return cache;
                cache = stamp == DateTime.MinValue ? new Dictionary<string, FlightState>()
                    : JsonSerializer.Deserialize<Dictionary<string, FlightState>>(File.ReadAllText(FilePath), Options) ?? new Dictionary<string, FlightState>();
                cacheStamp = stamp;
                return cache;
            }
            catch
            {
                return cache ??= new Dictionary<string, FlightState>();
            }
        }

        // Ручний статус (Auto = адміністратор нічого не виставляв).
        public static FlightState Manual(string code, DateTime departure, Dictionary<string, FlightState>? all = null) =>
            (all ?? LoadAll()).TryGetValue(Key(code, departure), out FlightState s) ? s : FlightState.Auto;

        public static void Set(string code, DateTime departure, FlightState state)
        {
            Dictionary<string, FlightState> all = new Dictionary<string, FlightState>(LoadAll());
            string key = Key(code, departure);
            if (state == FlightState.Auto) all.Remove(key); else all[key] = state;
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(all, Options));
            cache = null;
        }

        // Статус за часом.
        public static FlightState ByTime(DateTime departure, DateTime arrival)
        {
            DateTime now = DateTime.Now;
            if (now >= arrival) return FlightState.Landed;
            if (now >= departure) return FlightState.InFlight;
            if (departure - now <= TimeSpan.FromMinutes(45)) return FlightState.Boarding;
            if (departure - now <= TimeSpan.FromHours(24)) return FlightState.CheckIn;
            return FlightState.Scheduled;
        }

        public static FlightState Effective(string code, DateTime departure, DateTime arrival, Dictionary<string, FlightState>? all = null)
        {
            FlightState m = Manual(code, departure, all);
            return m == FlightState.Auto ? ByTime(departure, arrival) : m;
        }

        public static string Text(FlightState s) => s switch
        {
            FlightState.Auto => "Авто (за часом)",
            FlightState.Preparing => "Підготовка до польоту",
            FlightState.CheckIn => "Реєстрація",
            FlightState.Boarding => "Посадка",
            FlightState.Delayed => "Затримано",
            FlightState.InFlight => "В польоті",
            FlightState.Landed => "Прибув",
            FlightState.Cancelled => "Скасовано",
            _ => "Заплановано",
        };

        public static Color Color(FlightState s) => s switch
        {
            FlightState.Preparing => System.Drawing.Color.FromArgb(14, 165, 233),
            FlightState.CheckIn => System.Drawing.Color.FromArgb(234, 136, 20),
            FlightState.Boarding => System.Drawing.Color.FromArgb(219, 39, 119),
            FlightState.Delayed => System.Drawing.Color.FromArgb(220, 38, 38),
            FlightState.InFlight => System.Drawing.Color.FromArgb(124, 58, 237),
            FlightState.Landed => System.Drawing.Color.FromArgb(22, 163, 74),
            FlightState.Cancelled => System.Drawing.Color.FromArgb(148, 163, 184),
            _ => System.Drawing.Color.FromArgb(37, 99, 235),
        };
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FlyTime
{
    // Акаунт користувача. Пароль зберігається лише як хеш із сіллю (PBKDF2, префікс «v2:»; старі акаунти мають SHA-256)
    public sealed class UserAccount
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Salt { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime CreatedAt { get; set; }
        public bool Blocked { get; set; }          // заблокований адміністратором
    }

    // Локальні акаунти: %AppData%\FlyTime\users.json, поточний вхід = session.txt.
    // Методи повертають текст помилки або null, якщо все добре.
    public static class UserStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };
        private static UserAccount? current;
        private static bool sessionLoaded;

        private static string Folder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime");
        private static string UsersPath => Path.Combine(Folder, "users.json");
        private static string SessionPath => Path.Combine(Folder, "session.txt");

        // Хто зараз увійшов (null = гість).
        public static UserAccount? Current
        {
            get
            {
                if (!sessionLoaded)
                {
                    sessionLoaded = true;
                    try
                    {
                        if (File.Exists(SessionPath)) current = Find(Load(), File.ReadAllText(SessionPath).Trim());
                    }
                    catch
                    {
                        current = null;
                    }
                }
                return current;
            }
        }

        private static UserAccount? Find(List<UserAccount> users, string email) =>
            users.FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        private static List<UserAccount> Load() => SafeJson.LoadList<UserAccount>(UsersPath, Options);

        private static void Save(List<UserAccount> users)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(UsersPath, JsonSerializer.Serialize(users, Options));
        }

        private const string HashPrefix = "v2:";
        private const int Iterations = 100_000;

        // Старий формат (SHA-256), лишається лише для входу в уже створені акаунти.
        private static string HashLegacy(string salt, string password) =>
            Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password)));

        // Поточний формат: PBKDF2 (100 000 ітерацій, SHA-256).
        private static string Hash(string salt, string password) =>
            HashPrefix + Convert.ToBase64String(Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), Convert.FromBase64String(salt), Iterations, HashAlgorithmName.SHA256, 32));

        private static bool Same(string a, string b) =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));

        private static bool Verify(UserAccount user, string password) =>
            user.PasswordHash.StartsWith(HashPrefix, StringComparison.Ordinal)
                ? Same(user.PasswordHash, Hash(user.Salt, password))
                : Same(user.PasswordHash, HashLegacy(user.Salt, password));

        // Перевірка адреси стандартним розбором: відхиляє «a@.b.», «@@..x» тощо.
        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 254) return false;
            try
            {
                MailAddress addr = new MailAddress(email);
                string host = addr.Host;
                return addr.Address == email && host.Contains('.') &&
                       !host.StartsWith('.') && !host.EndsWith('.') && !host.Contains("..");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Ім'я: лише літери, пробіл, дефіс і апостроф.
        public static bool IsValidName(string name) =>
            name.All(c => char.IsLetter(c) || c == ' ' || c == '-' || c == '\'' || c == '’');

        private static void StartSession(UserAccount user)
        {
            current = user;
            sessionLoaded = true;
            Directory.CreateDirectory(Folder);
            File.WriteAllText(SessionPath, user.Email);
        }

        // Приводить номер до вигляду +380 000 00 00 00. Порожній рядок = номер не вказано.
        // Повертає null, якщо номер некоректний.
        public static string? NormalizePhone(string? input)
        {
            string raw = (input ?? "").Trim();
            if (raw.Length == 0) return "";
            if (raw.Any(ch => !char.IsDigit(ch) && !"+ -()".Contains(ch))) return null;

            string digits = new string(raw.Where(char.IsDigit).ToArray());
            if (digits.Length == 10 && digits[0] == '0') digits = "38" + digits;          // 067… → 38067…
            if (digits.Length == 12 && digits.StartsWith("380"))
                return "+380 " + digits.Substring(3, 2) + " " + digits.Substring(5, 3) + " " +
                       digits.Substring(8, 2) + " " + digits.Substring(10, 2);
            if (raw.StartsWith("+") && digits.Length >= 10 && digits.Length <= 15)       // іноземний номер
                return "+" + digits;
            return null;
        }

        // Додати або змінити номер телефону поточного користувача.
        public static string? UpdatePhone(string phone)
        {
            UserAccount? me = Current;
            if (me == null) return "Спочатку увійдіть в акаунт";
            string? normalized = NormalizePhone(phone);
            if (normalized == null) return "Невірний номер. Приклад: +380 67 123 45 67";

            List<UserAccount> users = Load();
            UserAccount? stored = Find(users, me.Email);
            if (stored == null) return "Акаунт не знайдено";
            stored.Phone = normalized;
            Save(users);
            me.Phone = normalized;
            return null;
        }

        // Реєстрація (телефон необов'язковий).
        public static string? Register(string name, string email, string phone, string password)
        {
            name = (name ?? "").Trim();
            email = (email ?? "").Trim();
            if (name.Length < 2) return "Введіть ім'я (щонайменше 2 літери)";
            if (!IsValidName(name)) return "Ім'я має містити лише літери";
            if (!IsValidEmail(email)) return "Введіть коректний email";
            string? normalizedPhone = NormalizePhone(phone);
            if (normalizedPhone == null) return "Невірний номер телефону. Приклад: +380 67 123 45 67";
            if ((password ?? "").Length < 6) return "Пароль має містити щонайменше 6 символів";

            List<UserAccount> users = Load();
            if (Find(users, email) != null) return "Акаунт з таким email уже існує, увійдіть";

            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            UserAccount user = new UserAccount
            {
                Name = name,
                Email = email,
                Phone = normalizedPhone,
                Salt = salt,
                PasswordHash = Hash(salt, password!),
                CreatedAt = DateTime.Now,
            };
            users.Add(user);
            Save(users);
            StartSession(user);
            return null;
        }

        // Вхід.
        public static string? Login(string email, string password)
        {
            List<UserAccount> users = Load();
            UserAccount? user = Find(users, (email ?? "").Trim());
            if (user == null) return "Акаунт не знайдено, зареєструйтесь";
            if (user.Blocked) return "Акаунт заблоковано адміністратором";
            if (!Verify(user, password ?? "")) return "Невірний пароль";
            if (!user.PasswordHash.StartsWith(HashPrefix, StringComparison.Ordinal))
            {
                user.PasswordHash = Hash(user.Salt, password ?? "");   // оновлення старого хеша до PBKDF2
                Save(users);
            }
            StartSession(user);
            return null;
        }

        public static void Logout()
        {
            current = null;
            sessionLoaded = true;
            try
            {
                if (File.Exists(SessionPath)) File.Delete(SessionPath);
            }
            catch
            {
            }
        }

        // ===== Для адміністратора =====

        public static List<UserAccount> All() => Load().OrderByDescending(u => u.CreatedAt).ToList();

        public static void SetBlocked(string email, bool blocked)
        {
            List<UserAccount> users = Load();
            UserAccount? u = Find(users, email);
            if (u == null) return;
            u.Blocked = blocked;
            Save(users);
        }

        public static string? ResetPassword(string email, string newPassword)
        {
            if ((newPassword ?? "").Length < 6) return "Пароль має містити щонайменше 6 символів";
            List<UserAccount> users = Load();
            UserAccount? u = Find(users, email);
            if (u == null) return "Акаунт не знайдено";
            u.Salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            u.PasswordHash = Hash(u.Salt, newPassword!);
            Save(users);
            return null;
        }

        public static void Delete(string email)
        {
            List<UserAccount> users = Load();
            users.RemoveAll(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            Save(users);
        }
    }
}

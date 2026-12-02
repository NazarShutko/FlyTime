using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FlyTime
{
    /// <summary>Акаунт користувача. Пароль зберігається лише як хеш (SHA-256 із сіллю).</summary>
    public sealed class UserAccount
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Salt { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Локальні акаунти: %AppData%\FlyTime\users.json, поточний вхід — session.txt.
    /// </summary>
    public static class UserStore
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };
        private static UserAccount? current;
        private static bool sessionLoaded;

        private static string Folder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FlyTime");
        private static string UsersPath => Path.Combine(Folder, "users.json");
        private static string SessionPath => Path.Combine(Folder, "session.txt");

        /// <summary>Хто зараз увійшов (null — гість).</summary>
        public static UserAccount? Current
        {
            get
            {
                if (!sessionLoaded)
                {
                    sessionLoaded = true;
                    try
                    {
                        if (File.Exists(SessionPath))
                        {
                            string email = File.ReadAllText(SessionPath).Trim();
                            current = Load().FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
                        }
                    }
                    catch
                    {
                        current = null;
                    }
                }
                return current;
            }
        }

        private static List<UserAccount> Load()
        {
            try
            {
                if (!File.Exists(UsersPath)) return new List<UserAccount>();
                return JsonSerializer.Deserialize<List<UserAccount>>(File.ReadAllText(UsersPath), Options) ?? new List<UserAccount>();
            }
            catch
            {
                return new List<UserAccount>();
            }
        }

        private static void Save(List<UserAccount> users)
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(UsersPath, JsonSerializer.Serialize(users, Options));
        }

        private static string Hash(string salt, string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + ":" + password));
            return Convert.ToBase64String(bytes);
        }

        private static void StartSession(UserAccount user)
        {
            current = user;
            sessionLoaded = true;
            Directory.CreateDirectory(Folder);
            File.WriteAllText(SessionPath, user.Email);
        }

        /// <summary>Реєстрація. Повертає текст помилки або null, якщо все добре.</summary>
        public static string? Register(string name, string email, string password)
        {
            name = (name ?? "").Trim();
            email = (email ?? "").Trim();
            if (name.Length < 2) return "Введіть ім'я (щонайменше 2 літери)";
            if (!email.Contains('@') || !email.Contains('.') || email.Length < 5) return "Введіть коректний email";
            if ((password ?? "").Length < 6) return "Пароль — щонайменше 6 символів";

            List<UserAccount> users = Load();
            if (users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return "Акаунт з таким email уже існує — увійдіть";

            string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            UserAccount user = new UserAccount
            {
                Name = name,
                Email = email,
                Salt = salt,
                PasswordHash = Hash(salt, password!),
                CreatedAt = DateTime.Now,
            };
            users.Add(user);
            Save(users);
            StartSession(user);
            return null;
        }

        /// <summary>Вхід. Повертає текст помилки або null.</summary>
        public static string? Login(string email, string password)
        {
            email = (email ?? "").Trim();
            UserAccount? user = Load().FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (user == null) return "Акаунт не знайдено — зареєструйтесь";
            if (user.PasswordHash != Hash(user.Salt, password ?? "")) return "Невірний пароль";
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
                // не критично
            }
        }
    }
}

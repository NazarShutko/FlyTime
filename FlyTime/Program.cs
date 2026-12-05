namespace FlyTime
{
    internal static class Program
    {
        private const int MaxAttempts = 3;                               // скільки помилок дозволено поспіль
        private static readonly TimeSpan LockTime = TimeSpan.FromSeconds(30);
        private static int failedAttempts;
        private static DateTime lockedUntil = DateTime.MinValue;

        // Точка входу в програму.
        [STAThread]
        static void Main()
        {
            // Налаштування програми (високий DPI, шрифт за замовчуванням тощо),
            // див. https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("[1] Вхід користувача");
                Console.WriteLine("[2] Вхід адміністратора");
                Console.WriteLine("[0] Вихід");
                Console.Write("> ");
                string? choice = Console.ReadLine();
                if (choice == "0") return;
                if (choice == "1") Application.Run(new Form1());          // після закриття = знову меню
                if (choice == "2" && AdminLogin()) Application.Run(new AdminForm());
            }
        }

        // Вхід адміністратора: після трьох помилок поспіль вхід блокується на 30 секунд.
        private static bool AdminLogin()
        {
            if (DateTime.Now < lockedUntil)
            {
                int left = (int)Math.Ceiling((lockedUntil - DateTime.Now).TotalSeconds);
                Console.WriteLine("Забагато невдалих спроб. Повторіть через " + left + " с. Натисніть будь-яку клавішу...");
                Console.ReadKey(true);
                return false;
            }

            Console.Write("Пароль адміністратора: ");
            if (!AdminAuth.Check(ReadPassword()))
            {
                failedAttempts++;
                if (failedAttempts >= MaxAttempts)
                {
                    failedAttempts = 0;
                    lockedUntil = DateTime.Now + LockTime;
                    Console.WriteLine("Невірний пароль. Вхід заблоковано на " + LockTime.TotalSeconds + " с. Натисніть будь-яку клавішу...");
                }
                else
                {
                    Console.WriteLine("Невірний пароль (спроба " + failedAttempts + " з " + MaxAttempts + "). Натисніть будь-яку клавішу...");
                }
                Console.ReadKey(true);
                return false;
            }

            failedAttempts = 0;
            if (AdminAuth.IsDefault) ForcePasswordChange();
            return true;
        }

        // Пароль за замовчуванням (admin) не можна залишити: його потрібно змінити під час першого входу.
        private static void ForcePasswordChange()
        {
            Console.WriteLine("Використовується пароль за замовчуванням. Встановіть новий пароль (щонайменше 6 символів).");
            while (true)
            {
                Console.Write("Новий пароль: ");
                string first = ReadPassword();
                Console.Write("Повторіть пароль: ");
                string second = ReadPassword();
                if (first != second)
                {
                    Console.WriteLine("Паролі не збігаються.");
                    continue;
                }
                string? error = AdminAuth.SetPassword(first);
                if (error == null)
                {
                    Console.WriteLine("Пароль змінено.");
                    return;
                }
                Console.WriteLine(error);
            }
        }

        // Введення пароля зірочками.
        private static string ReadPassword()
        {
            string pwd = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (pwd.Length > 0) { pwd = pwd[..^1]; Console.Write("\b \b"); }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    pwd += key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return pwd;
        }
    }
}

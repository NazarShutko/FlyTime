namespace FlyTime
{
    internal static class Program
    {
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
                if (choice == "2")
                {
                    Console.Write("Пароль адміністратора: ");
                    if (AdminAuth.Check(ReadPassword())) { Application.Run(new AdminForm()); continue; }
                    Console.WriteLine("Невірний пароль. Натисніть будь-яку клавішу...");
                    Console.ReadKey(true);
                }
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

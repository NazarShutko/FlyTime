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
                Console.Write("> ");
                string? choice = Console.ReadLine();
                if (choice == "1") { Application.Run(new Form1());  break; }
                //if (choice == "2") { Application.Run(new Form2());  break; }
            }
        }
    }
}
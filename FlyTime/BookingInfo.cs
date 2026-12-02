using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace FlyTime
{
    public enum CabinClass { Economy = 0, Comfort = 1, Business = 2, First = 3 }

    // Салон літака: ряди, групи крісел між проходами (напр. {A,B,C} | {D,E,F}), доплата за місце ($),
    // кольори і розмір крісла / ширина проходу в сітці праворуч.
    public sealed record Cabin(CabinClass Class, string Name, string ShortName, int FirstRow, int LastRow,
        string[][] Groups, int Surcharge, Color Main, Color Dark, float GridSeat, float GridAisle)
    {
        public int RowCount => LastRow - FirstRow + 1;
        public int SeatsPerRow => Groups.Sum(g => g.Length);

        // Індекс у масиві = значення CabinClass (порядок вкладок).
        public static readonly Cabin[] All =
        {
            new Cabin(CabinClass.Economy, "Економ-клас", "Економ", 15, 32,
                new[] { new[] { "A", "B", "C" }, new[] { "D", "E", "F" } },
                0, Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61), 38, 26),
            new Cabin(CabinClass.Comfort, "Комфорт-клас", "Комфорт", 7, 14,
                new[] { new[] { "A", "B" }, new[] { "C", "D" }, new[] { "E", "F" } },
                40, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), 38, 22),
            new Cabin(CabinClass.Business, "Бізнес-клас", "Бізнес", 3, 6,
                new[] { new[] { "A", "C" }, new[] { "D", "F" } },
                220, Color.FromArgb(234, 146, 32), Color.FromArgb(194, 105, 12), 44, 48),
            new Cabin(CabinClass.First, "Перший клас", "Перший", 1, 2,
                new[] { new[] { "A" }, new[] { "F" } },
                520, Color.FromArgb(99, 102, 241), Color.FromArgb(67, 56, 202), 50, 90),
        };

        public static Cabin Get(CabinClass c) => All[(int)c];
    }

    public sealed record SeatRef(CabinClass Class, int Row, string Letter)
    {
        public string Key => Row + Letter;
    }

    // Варіант зареєстрованого багажу. Price = доплата за пасажира ($), Included = входить у тариф.
    public sealed record BaggageOption(string Title, string Description, int Pieces, int Kg, int Price, bool Included = false)
    {
        // Перший варіант = те, що вже входить у тариф цього класу.
        public static List<BaggageOption> For(CabinClass c) => c switch
        {
            CabinClass.Comfort => new List<BaggageOption>
            {
                new("1 × 23 кг", "Входить у тариф", 1, 23, 0, true),
                new("2 × 23 кг", "Друге місце до 158 см", 2, 23, 30),
                new("1 × 32 кг", "Важкий замість 23 кг", 1, 32, 25),
                new("2 × 32 кг", "Два важкі місця", 2, 32, 65),
            },
            CabinClass.Business => new List<BaggageOption>
            {
                new("2 × 32 кг", "Входить у тариф", 2, 32, 0, true),
                new("3 × 32 кг", "Ще одне місце 32 кг", 3, 32, 70),
                new("4 × 32 кг", "Ще два місця по 32 кг", 4, 32, 130),
                new("2 × 32 + 45 кг", "Негабарит до 203 см", 3, 45, 90),
            },
            CabinClass.First => new List<BaggageOption>
            {
                new("3 × 32 кг", "Входить у тариф", 3, 32, 0, true),
                new("4 × 32 кг", "Ще одне місце 32 кг", 4, 32, 60),
                new("5 × 32 кг", "Ще два місця по 32 кг", 5, 32, 110),
                new("3 × 32 + 45 кг", "Негабарит до 203 см", 4, 45, 80),
            },
            _ => new List<BaggageOption>
            {
                new("Без багажу", "Лише ручна поклажа", 0, 0, 0, true),
                new("1 × 23 кг", "До 158 см (Д+Ш+В)", 1, 23, 35),
                new("2 × 23 кг", "До 158 см кожне", 2, 23, 60),
                new("1 × 32 кг", "Важкий, до 158 см", 1, 32, 55),
            },
        };

        // Що входить у тариф класу (для підказки).
        public static string AllowanceNote(CabinClass c) => c switch
        {
            CabinClass.Comfort => "Комфорт-клас: 1 × 23 кг уже входить у вартість",
            CabinClass.Business => "Бізнес-клас: 2 × 32 кг уже входять у вартість",
            CabinClass.First => "Перший клас: 3 × 32 кг уже входять у вартість",
            _ => "Економ-клас: зареєстрований багаж оплачується окремо",
        };

        // Ручна поклажа за класом.
        public static string HandLuggage(CabinClass c) => c >= CabinClass.Business ? "2 сумки до 8 кг" : "Сумка до 8 кг";
    }

    public sealed record ExtraService(string Title, string Description, int Price, bool Included)
    {
        public static List<ExtraService> For(CabinClass c) => new List<ExtraService>
        {
            new("Спортивне спорядження", "Лижі, велосипед, гольф", 45, false),
            new("Музичний інструмент", "Окреме місце в багажі", 40, false),
            new("Пріоритетна посадка", "Посадка та багаж першими", 12, c >= CabinClass.Business),
            new("Страхування багажу", "Компенсація до $1500", 9, c == CabinClass.First),
        };
    }

    // Усе, що користувач обрав під час бронювання.
    public sealed class BookingInfo
    {
        public Flight Flight { get; }
        public string FromText { get; }
        public string ToText { get; }
        public string FromCode { get; }
        public string ToCode { get; }
        public string DateText { get; }
        public int Passengers { get; set; } = 1;

        // Туди й назад: дата зворотного рейсу (null = в один бік).
        public DateTime? ReturnDate { get; set; }

        // Це бронювання зворотного рейсу (додому).
        public bool IsReturnLeg { get; set; }

        public List<SeatRef> Seats { get; } = new List<SeatRef>();
        public BaggageOption? Baggage { get; set; }
        // Обрані платні послуги (включені в тариф сюди не потрапляють).
        public List<string> Extras { get; } = new List<string>();

        public BookingInfo(Flight flight, string fromText, string toText, string fromCode, string toCode, string dateText)
        {
            Flight = flight;
            FromText = fromText;
            ToText = toText;
            FromCode = fromCode;
            ToCode = toCode;
            DateText = dateText;
        }

        // Клас подорожі визначається найвищим обраним місцем.
        public CabinClass TravelClass => Seats.Count == 0 ? CabinClass.Economy : Seats.Max(s => s.Class);

        public int TicketCost => Flight.Price * Passengers;
        public int SeatsCost => Seats.Sum(s => Cabin.Get(s.Class).Surcharge);
        public int BaggageCost => (Baggage?.Price ?? 0) * Passengers;
        public int ExtrasCost => ExtraService.For(TravelClass).Where(e => !e.Included && Extras.Contains(e.Title)).Sum(e => e.Price) * Passengers;
        public int Total => TicketCost + SeatsCost + BaggageCost + ExtrasCost;

        public string SeatsText => Seats.Count == 0 ? "під час реєстрації" : string.Join(", ", Seats.Select(s => s.Key));
    }
}

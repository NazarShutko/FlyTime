using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace FlyTime
{
    public enum CabinClass { Economy = 0, Comfort = 1, Business = 2, First = 3 }

    /// <summary>Салон літака: ряди, розкладка крісел, доплата і кольори.</summary>
    public sealed class Cabin
    {
        public CabinClass Class { get; }
        public string Name { get; }
        public string ShortName { get; }
        public int FirstRow { get; }
        public int LastRow { get; }
        /// <summary>Групи крісел між проходами, напр. {A,B,C} | {D,E,F}.</summary>
        public string[][] Groups { get; }
        /// <summary>Доплата за місце в цьому салоні, $.</summary>
        public int Surcharge { get; }
        public Color Main { get; }
        public Color Dark { get; }
        /// <summary>Розмір крісла і ширина проходу в сітці праворуч.</summary>
        public float GridSeat { get; }
        public float GridAisle { get; }
        /// <summary>Скільки відсотків місць уже зайнято (тестові дані).</summary>
        public int OccupiedPercent { get; }

        public int RowCount => LastRow - FirstRow + 1;
        public int SeatsPerRow => Groups.Sum(g => g.Length);
        public string RowsText => FirstRow + "–" + LastRow + " ряди";

        private Cabin(CabinClass cls, string name, string shortName, int firstRow, int lastRow, string[][] groups,
            int surcharge, Color main, Color dark, float gridSeat, float gridAisle, int occupied)
        {
            Class = cls;
            Name = name;
            ShortName = shortName;
            FirstRow = firstRow;
            LastRow = lastRow;
            Groups = groups;
            Surcharge = surcharge;
            Main = main;
            Dark = dark;
            GridSeat = gridSeat;
            GridAisle = gridAisle;
            OccupiedPercent = occupied;
        }

        /// <summary>Індекс у масиві = значення CabinClass (порядок вкладок).</summary>
        public static readonly Cabin[] All =
        {
            new Cabin(CabinClass.Economy, "Економ-клас", "Економ", 15, 32,
                new[] { new[] { "A", "B", "C" }, new[] { "D", "E", "F" } },
                0, Color.FromArgb(22, 163, 74), Color.FromArgb(21, 128, 61), 38, 26, 45),
            new Cabin(CabinClass.Comfort, "Комфорт-клас", "Комфорт", 7, 14,
                new[] { new[] { "A", "B" }, new[] { "C", "D" }, new[] { "E", "F" } },
                40, Color.FromArgb(37, 99, 235), Color.FromArgb(29, 78, 216), 38, 22, 40),
            new Cabin(CabinClass.Business, "Бізнес-клас", "Бізнес", 3, 6,
                new[] { new[] { "A", "C" }, new[] { "D", "F" } },
                220, Color.FromArgb(234, 146, 32), Color.FromArgb(194, 105, 12), 44, 48, 35),
            new Cabin(CabinClass.First, "Перший клас", "Перший", 1, 2,
                new[] { new[] { "A" }, new[] { "F" } },
                520, Color.FromArgb(99, 102, 241), Color.FromArgb(67, 56, 202), 50, 90, 25),
        };

        public static Cabin Get(CabinClass c) => All[(int)c];

        public static Cabin ForRow(int row) => All.First(c => row >= c.FirstRow && row <= c.LastRow);
    }

    public sealed class SeatRef
    {
        public CabinClass Class { get; }
        public int Row { get; }
        public string Letter { get; }
        public string Key => Row + Letter;

        public SeatRef(CabinClass cls, int row, string letter)
        {
            Class = cls;
            Row = row;
            Letter = letter;
        }
    }

    public sealed class BaggageOption
    {
        public string Title { get; }
        public string Description { get; }
        public int Pieces { get; }
        public int Kg { get; }
        /// <summary>Доплата за пасажира, $ (0 — включено у квиток).</summary>
        public int Price { get; }
        public bool Included { get; }

        public BaggageOption(string title, string description, int pieces, int kg, int price, bool included = false)
        {
            Title = title;
            Description = description;
            Pieces = pieces;
            Kg = kg;
            Price = price;
            Included = included;
        }

        /// <summary>Перший варіант — те, що вже входить у тариф цього класу.</summary>
        public static List<BaggageOption> For(CabinClass c)
        {
            switch (c)
            {
                case CabinClass.Comfort:
                    return new List<BaggageOption>
                    {
                        new BaggageOption("1 × 23 кг", "Входить у тариф", 1, 23, 0, true),
                        new BaggageOption("2 × 23 кг", "Друге місце до 158 см", 2, 23, 30),
                        new BaggageOption("1 × 32 кг", "Важкий замість 23 кг", 1, 32, 25),
                        new BaggageOption("2 × 32 кг", "Два важкі місця", 2, 32, 65),
                    };
                case CabinClass.Business:
                    return new List<BaggageOption>
                    {
                        new BaggageOption("2 × 32 кг", "Входить у тариф", 2, 32, 0, true),
                        new BaggageOption("3 × 32 кг", "Ще одне місце 32 кг", 3, 32, 70),
                        new BaggageOption("4 × 32 кг", "Ще два місця по 32 кг", 4, 32, 130),
                        new BaggageOption("2 × 32 + 45 кг", "Негабарит до 203 см", 3, 45, 90),
                    };
                case CabinClass.First:
                    return new List<BaggageOption>
                    {
                        new BaggageOption("3 × 32 кг", "Входить у тариф", 3, 32, 0, true),
                        new BaggageOption("4 × 32 кг", "Ще одне місце 32 кг", 4, 32, 60),
                        new BaggageOption("5 × 32 кг", "Ще два місця по 32 кг", 5, 32, 110),
                        new BaggageOption("3 × 32 + 45 кг", "Негабарит до 203 см", 4, 45, 80),
                    };
                default:
                    return new List<BaggageOption>
                    {
                        new BaggageOption("Без багажу", "Лише ручна поклажа", 0, 0, 0, true),
                        new BaggageOption("1 × 23 кг", "До 158 см (Д+Ш+В)", 1, 23, 35),
                        new BaggageOption("2 × 23 кг", "До 158 см кожне", 2, 23, 60),
                        new BaggageOption("1 × 32 кг", "Важкий, до 158 см", 1, 32, 55),
                    };
            }
        }

        /// <summary>Що входить у тариф класу (для підказки).</summary>
        public static string AllowanceNote(CabinClass c)
        {
            switch (c)
            {
                case CabinClass.Comfort: return "Комфорт-клас: 1 × 23 кг уже входить у вартість";
                case CabinClass.Business: return "Бізнес-клас: 2 × 32 кг уже входять у вартість";
                case CabinClass.First: return "Перший клас: 3 × 32 кг уже входять у вартість";
                default: return "Економ-клас: зареєстрований багаж оплачується окремо";
            }
        }

        /// <summary>Ручна поклажа за класом.</summary>
        public static string HandLuggage(CabinClass c)
        {
            return c >= CabinClass.Business ? "2 сумки до 8 кг" : "Сумка до 8 кг";
        }
    }

    public sealed class ExtraService
    {
        public string Title { get; }
        public string Description { get; }
        public int Price { get; }
        public bool Included { get; }

        public ExtraService(string title, string description, int price, bool included)
        {
            Title = title;
            Description = description;
            Price = price;
            Included = included;
        }

        public static List<ExtraService> For(CabinClass c)
        {
            return new List<ExtraService>
            {
                new ExtraService("Спортивне спорядження", "Лижі, велосипед, гольф", 45, false),
                new ExtraService("Музичний інструмент", "Окреме місце в багажі", 40, false),
                new ExtraService("Пріоритетна посадка", "Посадка та багаж першими", 12, c >= CabinClass.Business),
                new ExtraService("Страхування багажу", "Компенсація до $1500", 9, c == CabinClass.First),
            };
        }
    }

    /// <summary>Усе, що користувач обрав під час бронювання.</summary>
    public sealed class BookingInfo
    {
        public Flight Flight { get; }
        public string FromText { get; }
        public string ToText { get; }
        public string FromCode { get; }
        public string ToCode { get; }
        public string DateText { get; }
        public int Passengers { get; set; } = 1;

        public List<SeatRef> Seats { get; } = new List<SeatRef>();
        public BaggageOption? Baggage { get; set; }
        /// <summary>Обрані платні послуги (включені в тариф сюди не потрапляють).</summary>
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

        /// <summary>Клас подорожі визначається найвищим обраним місцем.</summary>
        public CabinClass TravelClass => Seats.Count == 0 ? CabinClass.Economy : Seats.Max(s => s.Class);

        public int TicketCost => Flight.Price * Passengers;
        public int SeatsCost => Seats.Sum(s => Cabin.Get(s.Class).Surcharge);
        public int BaggageCost => (Baggage?.Price ?? 0) * Passengers;

        public int ExtrasCost
        {
            get
            {
                List<ExtraService> list = ExtraService.For(TravelClass);
                return list.Where(e => !e.Included && Extras.Contains(e.Title)).Sum(e => e.Price) * Passengers;
            }
        }

        public int Total => TicketCost + SeatsCost + BaggageCost + ExtrasCost;

        public string SeatsText => Seats.Count == 0
            ? "під час реєстрації"
            : string.Join(", ", Seats.Select(s => s.Key));
    }
}

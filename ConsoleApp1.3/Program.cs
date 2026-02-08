using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TradeManagementSystem
{
    // Интерфейс для товаров, на которые можно применять скидку
    public interface IDiscountable
    {
        decimal ApplyDiscount(decimal percentage);
        bool CanApplyDiscount { get; }
    }

    // Абстрактный базовый класс для всех товаров
    public abstract class Product
    {
        public string Name { get; protected set; }          // название товара
        public string Article { get; protected set; }       // артикул (уникальный код)
        public decimal Price { get; protected set; }        // цена за единицу
        public int StockQuantity { get; set; }              // количество на складе
        public DateTime ArrivalDate { get; protected set; } // дата поступления

        // Статическое поле — общее количество всех товаров в системе
        public static int TotalProducts { get; private set; }

        protected Product(string name, string article, decimal price, int quantity)
        {
            Name = name;
            Article = article;
            Price = price;
            StockQuantity = quantity;
            ArrivalDate = DateTime.Now;
            TotalProducts++;
        }

        // Абстрактные методы — должны быть реализованы в наследниках
        public abstract void DisplayInfo();
        public abstract string GetCategory();

        // Виртуальный метод — можно переопределить
        public virtual decimal GetFinalPrice()
        {
            return Price;
        }

        // Статический метод
        public static void ShowTotalProducts()
        {
            Console.WriteLine($"Всего товаров в системе: {TotalProducts}");
        }

        ~Product()
        {
            TotalProducts--;
        }
    }

    // Электроника — может иметь скидку
    public class Electronics : Product, IDiscountable
    {
        public string Brand { get; private set; }
        public int WarrantyMonths { get; private set; }
        public bool HasDiscount { get; set; }

        public Electronics(string name, string article, decimal price, int quantity,
                          string brand, int warrantyMonths)
            : base(name, article, price, quantity)
        {
            Brand = brand;
            WarrantyMonths = warrantyMonths;
            HasDiscount = false;
        }

        public bool CanApplyDiscount => HasDiscount;

        public decimal ApplyDiscount(decimal percentage)
        {
            if (!CanApplyDiscount)
            {
                Console.WriteLine("На этот товар скидка не предусмотрена.");
                return Price;
            }

            if (percentage < 0 || percentage > 90)
            {
                Console.WriteLine("Недопустимый процент скидки (0–90%).");
                return Price;
            }

            decimal discountAmount = Price * (percentage / 100);
            decimal newPrice = Price - discountAmount;
            Console.WriteLine($"Скидка {percentage}% применена. Новая цена: {newPrice:C}");
            return newPrice;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Электроника] {Name}");
            Console.WriteLine($"  Артикул: {Article}");
            Console.WriteLine($"  Цена:    {Price:C}");
            Console.WriteLine($"  На складе: {StockQuantity} шт.");
            Console.WriteLine($"  Бренд:   {Brand}");
            Console.WriteLine($"  Гарантия: {WarrantyMonths} мес.");
            Console.WriteLine($"  Скидка возможна: {(CanApplyDiscount ? "Да" : "Нет")}");
        }

        public override string GetCategory() => "Электроника";
    }

    // Одежда — может иметь скидку
    public class Clothing : Product, IDiscountable
    {
        public string Size { get; private set; }
        public string Color { get; private set; }
        public string Material { get; private set; }
        public bool HasDiscount { get; set; }

        public Clothing(string name, string article, decimal price, int quantity,
                       string size, string color, string material)
            : base(name, article, price, quantity)
        {
            Size = size;
            Color = color;
            Material = material;
            HasDiscount = true; // одежда обычно со скидками
        }

        public bool CanApplyDiscount => HasDiscount;

        public decimal ApplyDiscount(decimal percentage)
        {
            if (!CanApplyDiscount) return Price;

            decimal discount = Price * (percentage / 100);
            decimal newPrice = Price - discount;
            Console.WriteLine($"Скидка {percentage}% → новая цена: {newPrice:C}");
            return newPrice;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Одежда] {Name}");
            Console.WriteLine($"  Артикул:   {Article}");
            Console.WriteLine($"  Цена:      {Price:C}");
            Console.WriteLine($"  Размер:    {Size}");
            Console.WriteLine($"  Цвет:      {Color}");
            Console.WriteLine($"  Материал:  {Material}");
            Console.WriteLine($"  Остаток:   {StockQuantity} шт.");
        }

        public override string GetCategory() => "Одежда";
    }

    // Продукты питания — скидки не применяются
    public class Grocery : Product
    {
        public DateTime ExpirationDate { get; private set; }
        public string StorageCondition { get; private set; }

        public Grocery(string name, string article, decimal price, int quantity,
                      DateTime expiration, string storage)
            : base(name, article, price, quantity)
        {
            ExpirationDate = expiration;
            StorageCondition = storage;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"[Продукты] {Name}");
            Console.WriteLine($"  Артикул:         {Article}");
            Console.WriteLine($"  Цена:            {Price:C}");
            Console.WriteLine($"  Срок годности:  {ExpirationDate:dd.MM.yyyy}");
            Console.WriteLine($"  Условия хранения: {StorageCondition}");
            Console.WriteLine($"  Остаток:         {StockQuantity} шт.");
        }

        public override string GetCategory() => "Продукты питания";
    }

    // Статический класс для управления складом
    public static class InventoryManager
    {
        public static string StoreName { get; set; } = "Магазин 'Универсам'";

        public static void ShowLowStockWarning(List<Product> products)
        {
            Console.WriteLine("\n=== Товары с низким остатком (< 5 шт) ===");
            var lowStock = products.Where(p => p.StockQuantity < 5 && p.StockQuantity > 0).ToList();

            if (lowStock.Count == 0)
                Console.WriteLine("Все товары в достаточном количестве.");
            else
            {
                foreach (var p in lowStock)
                    Console.WriteLine($"  {p.Name} ({p.GetCategory()}) — осталось {p.StockQuantity} шт.");
            }
        }

        public static void ShowTotalInventoryValue(List<Product> products)
        {
            decimal total = products.Sum(p => p.Price * p.StockQuantity);
            Console.WriteLine($"\nОбщая стоимость товаров на складе: {total:C}");
        }

        public static void DisplayStoreInfo(List<Product> products)
        {
            Console.WriteLine($"\n=== {StoreName} ===");
            Console.WriteLine($"Всего позиций: {products.Count}");
            Console.WriteLine($"Всего товаров (стат.): {Product.TotalProducts}");
            Console.WriteLine($"Электроника: {products.OfType<Electronics>().Count()}");
            Console.WriteLine($"Одежда:      {products.OfType<Clothing>().Count()}");
            Console.WriteLine($"Продукты:    {products.OfType<Grocery>().Count()}");
        }
    }

    class Program
    {
        static List<Product> inventory = new List<Product>();
        static string dataFile = "inventory_data.txt";

        static void Main(string[] args)
        {
            ShowWelcomeMessage();

            bool running = true;
            while (running)
            {
                ShowMenu();
                string cmd = Console.ReadLine()?.Trim() ?? "";

                switch (cmd)
                {
                    case "1": AddProduct(); break;
                    case "2": ShowAllProducts(); break;
                    case "3": ApplyDiscountToProduct(); break;
                    case "4": ShowLowStockAndTotal(); break;
                    case "5": SaveToFile(); break;
                    case "6": LoadFromFile(); break;
                    case "7": ShowHelp(); break;
                    case "8":
                        Console.WriteLine("\nСпасибо за использование системы управления торговлей!");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда. Введите '7' для справки.");
                        break;
                }

                if (running)
                {
                    Console.WriteLine("\nНажмите любую клавишу...");
                    Console.ReadKey(true);
                }
            }
        }

        static void ShowWelcomeMessage()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("   СИСТЕМА УПРАВЛЕНИЯ ТОРГОВЛЕЙ   ");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine($"Добро пожаловать в {InventoryManager.StoreName}!");
            Console.WriteLine("Управляйте ассортиментом, применяйте скидки, следите за остатками.");
            Console.WriteLine("Введите '7' для справки.");
            Console.WriteLine("══════════════════════════════════════════════════════════\n");
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine($"[{InventoryManager.StoreName}]   Всего товаров: {inventory.Count}");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("1 → Добавить новый товар");
            Console.WriteLine("2 → Показать весь ассортимент");
            Console.WriteLine("3 → Применить скидку к товару");
            Console.WriteLine("4 → Показать низкий остаток и общую стоимость");
            Console.WriteLine("5 → Сохранить склад в файл");
            Console.WriteLine("6 → Загрузить склад из файла");
            Console.WriteLine("7 → Справка (HELP)");
            Console.WriteLine("8 → Выход");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.Write("→ ");
        }

        static void ShowHelp()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("                        СПРАВКА                           ");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("1. Добавить товар          — новый продукт в ассортимент");
            Console.WriteLine("2. Показать ассортимент    — список всех товаров");
            Console.WriteLine("3. Применить скидку        — только для электроники и одежды");
            Console.WriteLine("4. Низкий остаток + итого  — товары <5 шт + общая стоимость");
            Console.WriteLine("5–6. Сохранение / Загрузка — работа с файлом " + dataFile);
            Console.WriteLine("7. Справка                 — это окно");
            Console.WriteLine("8. Выход");
            Console.WriteLine("══════════════════════════════════════════════════════════");
        }

        static void AddProduct()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("                  ДОБАВЛЕНИЕ ТОВАРА                      ");
            Console.WriteLine("══════════════════════════════════════════════════════════");

            Console.WriteLine("Тип товара:");
            Console.WriteLine("1 — Электроника");
            Console.WriteLine("2 — Одежда");
            Console.WriteLine("3 — Продукты питания");
            Console.Write("→ ");

            string type = Console.ReadLine()?.Trim();

            Console.Write("Название: ");
            string name = Console.ReadLine()?.Trim() ?? "Без названия";

            Console.Write("Артикул: ");
            string article = Console.ReadLine()?.Trim() ?? Guid.NewGuid().ToString().Substring(0, 8);

            Console.Write("Цена (руб): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("Ошибка: некорректная цена.");
                return;
            }

            Console.Write("Количество на складе: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty < 0)
            {
                Console.WriteLine("Ошибка: некорректное количество.");
                return;
            }

            Product product = null;

            switch (type)
            {
                case "1":
                    Console.Write("Бренд: ");
                    string brand = Console.ReadLine()?.Trim() ?? "NoName";

                    Console.Write("Гарантия (мес): ");
                    int warranty = int.TryParse(Console.ReadLine(), out int w) ? w : 12;

                    product = new Electronics(name, article, price, qty, brand, warranty);
                    break;

                case "2":
                    Console.Write("Размер: ");
                    string size = Console.ReadLine()?.Trim() ?? "M";

                    Console.Write("Цвет: ");
                    string color = Console.ReadLine()?.Trim() ?? "Не указан";

                    Console.Write("Материал: ");
                    string material = Console.ReadLine()?.Trim() ?? "Хлопок";

                    product = new Clothing(name, article, price, qty, size, color, material);
                    break;

                case "3":
                    Console.Write("Срок годности (дд.мм.гггг): ");
                    if (!DateTime.TryParse(Console.ReadLine(), out DateTime exp))
                    {
                        Console.WriteLine("Некорректная дата → используется +7 дней.");
                        exp = DateTime.Now.AddDays(7);
                    }

                    Console.Write("Условия хранения: ");
                    string storage = Console.ReadLine()?.Trim() ?? "По умолчанию";

                    product = new Grocery(name, article, price, qty, exp, storage);
                    break;

                default:
                    Console.WriteLine("Неверный тип товара.");
                    return;
            }

            inventory.Add(product);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nТовар «{name}» успешно добавлен!");
            product.DisplayInfo();
            Console.ResetColor();
        }

        static void ShowAllProducts()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════════════════════════════");
            Console.WriteLine("                           АССОРТИМЕНТ МАГАЗИНА                           ");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════════════════");

            if (inventory.Count == 0)
            {
                Console.WriteLine("Ассортимент пуст.");
                return;
            }

            foreach (var p in inventory)
            {
                p.DisplayInfo();
                Console.WriteLine("  ────────────────────────────────────────");
            }

            Console.WriteLine($"\nВсего позиций: {inventory.Count}");
        }

        static void ApplyDiscountToProduct()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("                  ПРИМЕНЕНИЕ СКИДКИ                     ");
            Console.WriteLine("══════════════════════════════════════════════════════════");

            var discountable = inventory.OfType<IDiscountable>().Where(d => d.CanApplyDiscount).ToList();

            if (discountable.Count == 0)
            {
                Console.WriteLine("Нет товаров, на которые можно применить скидку.");
                return;
            }

            Console.WriteLine("Товары со скидкой:");
            for (int i = 0; i < discountable.Count; i++)
            {
                var p = discountable[i] as Product;
                Console.WriteLine($"{i + 1}. {p.Name} ({p.GetCategory()}) — {p.Price:C}");
            }

            Console.Write("\nВыберите номер товара → ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > discountable.Count)
            {
                Console.WriteLine("Неверный выбор.");
                return;
            }

            var selected = discountable[idx - 1];

            Console.Write("Процент скидки (0–90): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal percent))
            {
                Console.WriteLine("Некорректное значение.");
                return;
            }

            selected.ApplyDiscount(percent);
        }

        static void ShowLowStockAndTotal()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("         НИЗКИЙ ОСТАТОК И ОБЩАЯ СТОИМОСТЬ ТОВАРОВ        ");
            Console.WriteLine("══════════════════════════════════════════════════════════");

            InventoryManager.ShowLowStockWarning(inventory);
            InventoryManager.ShowTotalInventoryValue(inventory);
        }

        static void SaveToFile()
        {
            try
            {
                using (var w = new StreamWriter(dataFile))
                {
                    foreach (var p in inventory)
                    {
                        string type = p.GetType().Name;
                        w.WriteLine($"{type}|{p.Name}|{p.Article}|{p.Price}|{p.StockQuantity}|{p.ArrivalDate:yyyy-MM-dd}");
                    }
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Сохранено {inventory.Count} позиций в {dataFile}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
                Console.ResetColor();
            }
        }

        static void LoadFromFile()
        {
            if (!File.Exists(dataFile))
            {
                Console.WriteLine("Файл не найден.");
                return;
            }

            try
            {
                inventory.Clear();

                foreach (var line in File.ReadAllLines(dataFile))
                {
                    var parts = line.Split('|');
                    if (parts.Length < 6) continue;

                    string type = parts[0];
                    string name = parts[1];
                    string art = parts[2];
                    decimal price = decimal.Parse(parts[3]);
                    int qty = int.Parse(parts[4]);
                    DateTime arr = DateTime.Parse(parts[5]);

                    Product p = null;

                    if (type == nameof(Electronics))
                        p = new Electronics(name, art, price, qty, "Загружено", 12);
                    else if (type == nameof(Clothing))
                        p = new Clothing(name, art, price, qty, "M", "Не указан", "Не указан");
                    else if (type == nameof(Grocery))
                        p = new Grocery(name, art, price, qty, DateTime.Now.AddDays(7), "Не указано");

                    if (p != null)
                    {
                        p.StockQuantity = qty;
                        inventory.Add(p);
                    }
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Загружено {inventory.Count} товаров из {dataFile}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
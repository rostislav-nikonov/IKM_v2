using IKM_v2.Models;

namespace IKM_v2.Data
{
    /// <summary>
    /// Класс для инициализации базы данных тестовыми данными
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Заполнение базы данных тестовыми данными
        /// </summary>
        /// <param name="context">Контекст базы данных для заполнения</param>
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Customers.Any())
            {
                return;
            }

            var random = new Random();

            var customers = GenerateCustomers(random);
            context.Customers.AddRange(customers);
            context.SaveChanges();

            var products = GenerateProducts(random);
            context.Products.AddRange(products);
            context.SaveChanges();

            var orders = GenerateOrders(customers, random);
            context.Orders.AddRange(orders);
            context.SaveChanges();

            var orderItems = GenerateOrderItems(orders, products, random);
            context.OrderItems.AddRange(orderItems);
            context.SaveChanges();

            foreach (var order in orders)
            {
                var total = context.OrderItems
                    .Where(oi => oi.OrderId == order.Id)
                    .Sum(oi => oi.Quantity * oi.UnitPrice);
                order.TotalAmount = total;
            }
            context.SaveChanges();
        }


        /// Генерирует список тестовых клиентов

        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Список клиентов</returns>
        private static List<Customer> GenerateCustomers(Random random)
        {
            var firstNames = new[] { "Иван", "Петр", "Сергей", "Александр", "Дмитрий", "Андрей", "Михаил", "Алексей", "Николай", "Владимир",
                "Ольга", "Елена", "Татьяна", "Наталья", "Мария", "Анна", "Светлана", "Ирина", "Екатерина", "Юлия" };

            var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Смирнов", "Кузнецов", "Попов", "Соколов", "Лебедев", "Козлов", "Новиков",
                "Морозов", "Петров", "Волков", "Соловьев", "Васильев", "Зайцев", "Павлов", "Семенов", "Голубев", "Виноградов" };

            var domains = new[] { "mail.ru", "gmail.com", "yandex.ru", "outlook.com", "rambler.ru" };

            var customers = new List<Customer>();
            var count = random.Next(15, 21); // 15-20 клиентов

            for (int i = 0; i < count; i++)
            {
                var firstName = firstNames[random.Next(firstNames.Length)];
                var lastName = lastNames[random.Next(lastNames.Length)];
                var email = $"{firstName.ToLower()}.{lastName.ToLower()}{i}@{domains[random.Next(domains.Length)]}";
                var phone = $"+7{random.Next(900, 1000)}{random.Next(1000000, 10000000)}";

                customers.Add(new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Phone = phone,
                    Address = $"г. Москва, ул. {GetRandomStreet(random)}, д. {random.Next(1, 200)}, кв. {random.Next(1, 200)}"
                });
            }

            return customers;
        }

        /// <summary>
        /// Генерирует список тестовых товаров
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Список товаров</returns>
        private static List<Product> GenerateProducts(Random random)
        {
            var categories = new[] { "Электроника", "Одежда", "Обувь", "Мебель", "Бытовая техника", "Книги", "Спорт", "Игрушки", "Продукты", "Красота" };

            var productNames = new Dictionary<string, string[]>
            {
                { "Электроника", new[] { "Смартфон", "Ноутбук", "Планшет", "Наушники", "Клавиатура", "Мышь", "Монитор", "Принтер", "Камера", "Телевизор" } },
                { "Одежда", new[] { "Футболка", "Джинсы", "Платье", "Куртка", "Рубашка", "Брюки", "Юбка", "Свитер", "Пальто", "Шорты" } },
                { "Обувь", new[] { "Кроссовки", "Ботинки", "Туфли", "Сапоги", "Тапочки", "Сандалии", "Босоножки", "Валенки", "Резиновые сапоги", "Лоферы" } },
                { "Мебель", new[] { "Стол", "Стул", "Диван", "Кровать", "Шкаф", "Тумба", "Комод", "Полка", "Кресло", "Пуфик" } },
                { "Бытовая техника", new[] { "Холодильник", "Стиральная машина", "Микроволновка", "Чайник", "Утюг", "Пылесос", "Блендер", "Кофемашина", "Духовка", "Посудомойка" } },
                { "Книги", new[] { "Роман", "Детектив", "Фантастика", "Учебник", "Энциклопедия", "Справочник", "Сборник стихов", "Биография", "Мемуары", "Словарь" } },
                { "Спорт", new[] { "Мяч", "Гантели", "Скакалка", "Коврик", "Гиря", "Штанга", "Велосипед", "Ролики", "Лыжи", "Сноуборд" } },
                { "Игрушки", new[] { "Кукла", "Машинка", "Конструктор", "Пазл", "Мягкая игрушка", "Настольная игра", "Кубики", "Пирамидка", "Неваляшка", "Юла" } },
                { "Продукты", new[] { "Хлеб", "Молоко", "Яйца", "Мясо", "Рыба", "Овощи", "Фрукты", "Сыр", "Йогурт", "Сок" } },
                { "Красота", new[] { "Шампунь", "Крем", "Помада", "Тушь", "Тональник", "Духи", "Лак для ногтей", "Маска", "Скраб", "Сыворотка" } }
            };

            var products = new List<Product>();
            var count = random.Next(50, 61); // 50-60 товаров

            for (int i = 0; i < count; i++)
            {
                var category = categories[random.Next(categories.Length)];
                var productNameBase = productNames[category][random.Next(productNames[category].Length)];
                var productName = $"{productNameBase} {GetRandomBrand(random)}";

                products.Add(new Product
                {
                    Name = productName,
                    Description = $"Качественный товар категории {category}. Отличное соотношение цена/качество.",
                    Price = Math.Round((decimal)(random.NextDouble() * 50000 + 100), 2), // От 100 до 50100 рублей
                    StockQuantity = random.Next(0, 500),
                    Category = category
                });
            }

            return products;
        }

        /// <summary>
        /// Генерирует список тестовых заказов
        /// </summary>
        /// <param name="customers">Список клиентов для привязки заказов</param>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Список заказов</returns>
        private static List<Order> GenerateOrders(List<Customer> customers, Random random)
        {
            var statuses = new[] { "Новый", "В обработке", "Выполнен", "Отменен" };
            var orders = new List<Order>();
            var count = random.Next(50, 61); // 50-60 заказов

            var startDate = DateTime.Now.AddDays(-90); // Заказы за последние 90 дней

            for (int i = 0; i < count; i++)
            {
                var orderDate = startDate.AddDays(random.Next(0, 90));
                var customer = customers[random.Next(customers.Count)];

                orders.Add(new Order
                {
                    CustomerId = customer.Id,
                    OrderDate = orderDate,
                    Status = statuses[random.Next(statuses.Length)],
                    TotalAmount = 0 // Будет пересчитано после создания позиций
                });
            }

            return orders;
        }

        /// <summary>
        /// Генерирует список тестовых позиций заказа
        /// </summary>
        /// <param name="orders">Список заказов для привязки позиций</param>
        /// <param name="products">Список товаров для привязки позиций</param>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Список позиций заказа</returns>
        private static List<OrderItem> GenerateOrderItems(List<Order> orders, List<Product> products, Random random)
        {
            var orderItems = new List<OrderItem>();
            var count = random.Next(50, 101); // 50-100 позиций заказа

            for (int i = 0; i < count; i++)
            {
                var order = orders[random.Next(orders.Count)];
                var product = products[random.Next(products.Count)];
                var quantity = random.Next(1, 11); // От 1 до 10 штук
                var unitPrice = product.Price * (decimal)(0.8 + random.NextDouble() * 0.4); // Цена может отличаться от текущей на +-20%

                orderItems.Add(new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = quantity,
                    UnitPrice = Math.Round(unitPrice, 2)
                });
            }

            return orderItems;
        }

        /// <summary>
        /// Генерирует случайное название улицы
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Название улицы</returns>
        private static string GetRandomStreet(Random random)
        {
            var streets = new[] { "Ленина", "Пушкина", "Гагарина", "Мира", "Советская", "Центральная", "Молодежная", "Садовская", "Набережная", "Парковая" };
            return streets[random.Next(streets.Length)];
        }

        /// <summary>
        /// Генерирует случайное название бренда
        /// </summary>
        /// <param name="random">Генератор случайных чисел</param>
        /// <returns>Название бренда</returns>
        private static string GetRandomBrand(Random random)
        {
            var brands = new[] { "Premium", "Standard", "Elite", "Classic", "Pro", "Max", "Ultra", "Super", "Deluxe", "Basic" };
            return brands[random.Next(brands.Length)];
        }
    }
}

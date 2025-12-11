using AdBannerAPI.Data;
using AdBannerAPI.Models;

namespace AdBannerAPI.TestData
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Проверяем, есть ли уже данные
            if (context.Clients.Any())
            {
                return; // Данные уже есть
            }

            // 1. СОЗДАЕМ КЛИЕНТОВ (5 штук)
            var clients = new List<Client>
            {
                new Client { Name = "ООО Рога и Копыта", Email = "info@roga.ru", Phone = "+7 (999) 111-11-11" },
                new Client { Name = "ИП Петров", Email = "petrov@mail.ru", Phone = "+7 (999) 222-22-22" },
                new Client { Name = "ТехноМир", Email = "sales@technomir.com", Phone = "+7 (999) 333-33-33" },
                new Client { Name = "Быстрая Доставка", Email = "order@fast.ru", Phone = "+7 (999) 444-44-44" },
                new Client { Name = "Модный Стиль", Email = "style@fashion.ru", Phone = "+7 (999) 555-55-55" }
            };

            context.Clients.AddRange(clients);
            context.SaveChanges();

            // 2. СОЗДАЕМ КАМПАНИИ (по 2 на каждого клиента)
            var campaigns = new List<Campaign>();
            var random = new Random();

            foreach (var client in clients)
            {
                campaigns.Add(new Campaign
                {
                    Title = $"Летняя распродажа {client.Name}",
                    Description = "Специальные предложения на летний сезон",
                    StartDate = DateTime.Now.AddDays(-30),
                    EndDate = DateTime.Now.AddDays(60),
                    Budget = random.Next(10000, 100000),
                    ClientId = client.Id
                });

                campaigns.Add(new Campaign
                {
                    Title = $"Новогодняя акция {client.Name}",
                    Description = "Подготовка к новогодним праздникам",
                    StartDate = DateTime.Now.AddDays(-10),
                    EndDate = DateTime.Now.AddDays(90),
                    Budget = random.Next(50000, 200000),
                    ClientId = client.Id
                });
            }

            context.Campaigns.AddRange(campaigns);
            context.SaveChanges();

            // 3. СОЗДАЕМ БАННЕРЫ (по 5 на каждую кампанию)
            var banners = new List<Banner>();
            var bannerSizes = new[]
            {
                (728, 90),   // Leaderboard
                (300, 250),  // Medium Rectangle
                (300, 600),  // Half Page
                (970, 250),  // Billboard
                (320, 50)    // Mobile Banner
            };

            // НУЖНО ИСПРАВИТЬ: переменная client не доступна здесь
            // Будем использовать данные из campaigns

            foreach (var campaign in campaigns)
            {
                // Найдём клиента для этой кампании
                var campaignClient = clients.First(c => c.Id == campaign.ClientId);

                for (int i = 1; i <= 5; i++)
                {
                    var size = bannerSizes[i - 1];
                    banners.Add(new Banner
                    {
                        Name = $"Баннер {i} - {campaign.Title}",
                        ImageUrl = $"https://example.com/banners/banner{i}.jpg",
                        ClickUrl = $"https://{campaignClient.Name.ToLower().Replace(" ", "")}.ru/special",
                        Width = size.Item1,
                        Height = size.Item2,
                        Views = random.Next(100, 10000),
                        Clicks = random.Next(10, 1000),
                        CampaignId = campaign.Id
                    });
                }
            }

            context.Banners.AddRange(banners);
            context.SaveChanges();

            Console.WriteLine("База данных заполнена тестовыми данными!");
            Console.WriteLine($"Клиентов: {clients.Count}");
            Console.WriteLine($"Кампаний: {campaigns.Count}");
            Console.WriteLine($"Баннеров: {banners.Count}");
        }
    }
}
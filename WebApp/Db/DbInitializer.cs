using Microsoft.EntityFrameworkCore;
using WebApp.Entities;

namespace WebApp.Db
{
    /// <summary>
    /// Класс инициализации базы данных.
    /// Заполняет базу данных начальными данными.
    /// </summary>
    public class DbInitializer
    {
        /// <summary>
        /// Метод для инициализации базы данных и заполнения её начальными данными.
        /// </summary>
        public static void Initialize(AgencyDBContext context)
        {
            if(!context.Database.CanConnect())
            {
                // Якщо бази немає - створюємо її
                context.Database.EnsureCreated();
            }

            context.Database.Migrate();
            SeedOptions(context);
            context.SaveChanges();
            SeedNavigates(context);
            context.SaveChanges();
            SeedClientMessages(context);
            context.SaveChanges();
        }
        private static bool CheckIfTablesExist(AgencyDBContext context)
        {
            try
            {
                var optionsExist = context.Options.Any();
                var navigatesExist = context.Navigates.Any();
                var clientMessagesExist = context.ClientMessages.Any();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Заполняем таблицу Options начальными данными.
        /// </summary>
        private static void SeedOptions(AgencyDBContext context)
        {
            if (!context.Options.Any())
            {
                context.Options.AddRange(
                new Option()
                {
                    IsSystem = true,
                    Name = "site-logo",
                    Value = "Агенство Бе Бе",
                    Key = "<i class=\"fa fa-user-tie me-2\"></i>",
                },
                new Option()
                {
                    IsSystem = true,
                    Name = "site-description",
                    Value = "Мы самое лучшее агенство по сотрясанию воздуха",
                    Key = "<i class=\"fa fa-user-tie me-2\"></i>",
                },
                new Option()
                {
                    IsSystem = false,
                    Relation = "social-link",
                    Name = "Twitter",
                    Value = "https://x.com/?lang=ru",
                    Key = "<i class=\"fab fa-twitter fw-normal\"></i>",
                },
                new Option()
                {
                    IsSystem = false,
                    Relation = "social-link",
                    Name = "Facebook",
                    Value = "https://facebook.com/",
                    Key = "<i class=\"fab fa-facebook-f fw-normal\"></i>",
                },
                new Option()
                {
                    IsSystem = false,
                    Relation = "social-link",
                    Name = "LinkedIn",
                    Value = "https://www.linkedin.com/",
                    Key = "<i class=\"fab fa-linkedin-in fw-normal\"></i>",
                },
                new Option()
                {
                    IsSystem = false,
                    Relation = "social-link",
                    Name = "Instagram",
                    Value = "https://www.instagram.com/",
                    Key = "<i class=\"fab fa-instagram fw-normal\"></i>",
                },
                new Option()
                {
                    IsSystem = false,
                    Relation = "social-link",
                    Name = "YouTube",
                    Value = "https://www.youtube.com/",
                    Key = "<i class=\"fab fa-youtube fw-normal\"></i>",
                },
                new Option()
                {
                    IsSystem = true,
                    Relation = "contact-info",
                    Name = "Address",
                    Value = "Африка, Зимбабве, 3й Баобаб справа",
                    Key = "<i class=\"fa fa-map-marker-alt me-2\"></i>",
                },
                new Option()
                {
                    IsSystem = true,
                    Relation = "contact-info",
                    Name = "Phone",
                    Value = "+012 345 6789",
                    Key = "<i class=\"fa fa-phone-alt me-2\"></i>",
                },
                new Option()
                {
                    IsSystem = true,
                    Relation = "contact-info",
                    Name = "Email",
                    Value = "info@example.com",
                    Key = "<i class=\"fa fa-envelope-open me-2\"></i>",
                }
                );
            }
        }

        /// <summary>
        /// Заполняем таблицу Navigates начальными данными.
        /// </summary>
        private static void SeedNavigates(AgencyDBContext context)
        {
            if (!context.Navigates.Any())
            {
                // Открываем соединение
                context.Database.OpenConnection();

                try
                {
                    // Разрешаем вставку собственных Id
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT Navigates ON");

                    context.Navigates.AddRange(
                        new Navigate
                        {
                            Id = 1,
                            Title = "Главная",
                            Href = "/home/index",
                            Order = 1,
                            ParentID = null
                        },
                        new Navigate
                        {
                            Id = 2,
                            Title = "Блог",
                            Href = "/blog/index",
                            Order = 2,
                            ParentID = null
                        },
                        new Navigate
                        {
                            Id = 3,
                            Title = "О Нас",
                            Href = "/about/index",
                            Order = 3,
                            ParentID = null
                        },
                        new Navigate
                        {
                            Id = 4,
                            Title = "Связаться с нами",
                            Href = "/about/contactus",
                            Order = 1,
                            ParentID = 3
                        },
                        new Navigate
                        {
                            Id = 5,
                            Title = "Услуги",
                            Href = "/about/services",
                            Order = 2,
                            ParentID = 3
                        },
                        new Navigate
                        {
                            Id = 6,
                            Title = "Новости",
                            Href = "/blog/news",
                            Order = 1,
                            ParentID = 2
                        },
                        new Navigate
                        {
                            Id = 7,
                            Title = "Инновации",
                            Href = "/blog/innovation",
                            Order = 2,
                            ParentID = 2
                        },
                        new Navigate
                        {
                            Id = 8,
                            Title = "Архив",
                            Href = "/blog/archive",
                            Order = 3,
                            ParentID = 2
                        }
                    );

                    context.SaveChanges();

                    // Отключаем разрешение вставки собственных Id
                    context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT Navigates OFF");
                }
                finally
                {
                    // Закрываем соединение даже при ошибках
                    context.Database.CloseConnection();
                }
            }
        }

        /// <summary>
        /// Заполняем таблицу ClientMessages начальными данными.
        /// </summary>
        private static void SeedClientMessages(AgencyDBContext context)
        {
            if (!context.ClientMessages.Any())
            {
                context.ClientMessages.AddRange(
                    new ClientMessage
                    {
                        UserName = "John Doe",
                        UserEmail = "john.doe@example.com",
                        Subject = "Inquiry about product",
                        Message = "I would like to know more about your product.",
                        DateOfCreated = new DateTime(2025, 10, 28),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Jane Smith",
                        UserEmail = "jane.smith@example.com",
                        Subject = "Request for support",
                        Message = "Can you help me with my account issues?",
                        DateOfCreated = new DateTime(2025, 10, 29),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Michael Johnson",
                        UserEmail = "michael.johnson@example.com",
                        Subject = "Billing question",
                        Message = "I was charged twice for my last order. Please assist.",
                        DateOfCreated = new DateTime(2025, 10, 30),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Emily Davis",
                        UserEmail = "emily.davis@example.com",
                        Subject = "Feedback on website",
                        Message = "Your website is great, but the checkout process could be smoother.",
                        DateOfCreated = new DateTime(2025, 10, 31),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Robert Brown",
                        UserEmail = "robert.brown@example.com",
                        Subject = "Feature request",
                        Message = "Can you add dark mode to your app?",
                        DateOfCreated = new DateTime(2025, 11, 1),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Laura Wilson",
                        UserEmail = "laura.wilson@example.com",
                        Subject = "Login issue",
                        Message = "I can’t log into my account after the update.",
                        DateOfCreated = new DateTime(2025, 11, 2),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "David Miller",
                        UserEmail = "david.miller@example.com",
                        Subject = "Refund request",
                        Message = "I would like a refund for my recent purchase.",
                        DateOfCreated = new DateTime(2025, 11, 3),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Sophia Anderson",
                        UserEmail = "sophia.anderson@example.com",
                        Subject = "Shipping delay",
                        Message = "My order hasn’t arrived yet, even though it’s been a week.",
                        DateOfCreated = new DateTime(2025, 11, 4),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Daniel Martinez",
                        UserEmail = "daniel.martinez@example.com",
                        Subject = "Account deletion",
                        Message = "Please delete my account and confirm once done.",
                        DateOfCreated = new DateTime(2025, 11, 5),
                        IsAnswered = false
                    },
                    new ClientMessage
                    {
                        UserName = "Olivia Taylor",
                        UserEmail = "olivia.taylor@example.com",
                        Subject = "Partnership inquiry",
                        Message = "I’m interested in a potential collaboration. Whom should I contact?",
                        DateOfCreated = new DateTime(2025, 11, 6),
                        IsAnswered = false
                    }
                );
            }
        }
    }
}

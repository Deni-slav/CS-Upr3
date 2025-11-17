using System;
using System.Net.Http;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace UPR3_InternetData
{
    class Program
    {
        static async Task Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Упражнение №3 – Меню ===");
                Console.WriteLine("1) Whois подобна заявка (IP → държава)");
                Console.WriteLine("2) Текущо местно време (извличане от HTML)");
                Console.WriteLine("3) Извличане на новини (web scraping)");
                Console.WriteLine("0) Изход");
                Console.Write("Избери: ");
                var key = Console.ReadLine();

                try
                {
                    switch (key)
                    {
                        case "1": await Task1_Whois(); break;
                        case "2": await Task2_LocalTime(); break;
                        case "3": await Task3_ScrapeNews(); break;
                        case "0": return;
                        default: Console.WriteLine("Невалиден избор."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("⚠ Грешка: " + ex.Message);
                }
            }
        }

        // ---------------- Задача 1 ----------------
        static async Task Task1_Whois()
        {
            Console.Write("Въведи IP (или Enter за пример 195.24.90.1): ");
            string ip = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ip)) ip = "195.24.90.1";

            string url = $"https://ipapi.co/{ip}/country_name/";

            using var client = new HttpClient();
            string response = await client.GetStringAsync(url);

            Console.WriteLine($"Държава: {response}");
        }

        // ---------------- Задача 2 ----------------
        static async Task Task2_LocalTime()
        {
            string url = "https://www.timeanddate.com/worldclock/bulgaria/sofia";

            using var client = new HttpClient();
            string html = await client.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // Елементът, съдържащ часа е с id="ct"
            var timeNode = doc.DocumentNode.SelectSingleNode("//span[@id='ct']");

            if (timeNode != null)
                Console.WriteLine("Текущо време в София: " + timeNode.InnerText.Trim());
            else
                Console.WriteLine("Не успях да извлека часа.");
        }

        // ---------------- Задача 3 ----------------
        static async Task Task3_ScrapeNews()
        {
            string url = "https://www.mediapool.bg/";

            using var client = new HttpClient();
            string html = await client.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // Заглавията на новини в Mediapool са <h3> елементи
            var newsNodes = doc.DocumentNode.SelectNodes("//h3");

            Console.WriteLine("\n=== Новини (филтрирани Covid/пандемия) ===\n");

            if (newsNodes != null)
            {
                foreach (var n in newsNodes)
                {
                    string title = n.InnerText.Trim();

                    // Филтър: махаме Covid новини
                    if (title.Contains("Covid", StringComparison.OrdinalIgnoreCase) ||
                        title.Contains("Ковид") ||
                        title.Contains("пандем"))
                        continue;

                    Console.WriteLine("- " + title);
                }
            }
            else
            {
                Console.WriteLine("Не открих новини.");
            }
        }
    }
}

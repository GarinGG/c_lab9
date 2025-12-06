using HtmlAgilityPack;
using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Введите URL сайта: ");
        string url = Console.ReadLine() ?? "https://example.com";

        try
        {
            HtmlWeb web = new HtmlWeb();
            HtmlDocument doc = await web.LoadFromWebAsync(url);
            var titleNode = doc.DocumentNode.SelectSingleNode("//title");

            if (titleNode != null)
            {
                Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
            }
            else
            {
                Console.WriteLine("Заголовок не найден.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}
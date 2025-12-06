//using Newtonsoft.Json;
//using MyClass;
//using HtmlAgilityPack;
//using System.Threading.Tasks;

namespace Nazarenko_ISP_233_Laba9
{
    internal class Person
    {
        //public delegate void MessageHandler(string text);

        //public delegate void NumberHandler(int number);

        


        static async Task Main(string[] args)
        {
            //Person2 person = new("Denis");
            //Fruit apple = new() { Name = "Apple", Quantity = 5 };
            //string json = JsonConvert.SerializeObject(apple);
            //Console.WriteLine($"JSON: { json}");

            //var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            //Console.WriteLine($"{deserialized.Name}; {deserialized.Quantity}");

            //Console.Write("Введите URL: ");
            //string? url = Console.ReadLine();
            //if (string.IsNullOrWhiteSpace(url))
            //{
            //    try
            //    {
            //        HttpClient client = new();
            //        string html = await client.GetStringAsync(url);
            //        HtmlDocument doc = new(); 
            //        doc.LoadHtml(html);
            //        var titleNode = doc.DocumentNode.SelectSingleNode("//title");
            //        if (titleNode != null) {
            //            Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
            //                } else
            //        {
            //            Console.WriteLine("Заголовок страницы не найден");
            //        }


            //    }
            //    catch(Exception ex)
            //    {
            //        Console.WriteLine(ex.Message);
            //    }
            //} else
            //{
            //    Console.WriteLine("URL отсутствует");
            //}

            //string? name = null;
            //Console.WriteLine(name?.Length);
            //string? name2 = null;
            //string resalt = name ?? "Default";
            //Console.WriteLine(resalt);

            //int? num = null;
            //Console.WriteLine(num);
            //num = 10;
            //Console.WriteLine(num);

            //MessageHandler handler = ShowMassge;
            //handler("hello");

            //NumberHandler handler2 = Double;
            //handler2 += Square;
            //handler2(15);

            //Player player = new();
            //player.OnDeath += PlayerDie;
            //player.OnDeath += ShowGame;
            //player.TakeDamage(100);


        }

        //static void ShowGame()  
        //{
        //    Console.WriteLine("Game Over");
        //}
        //static void PlayerDie()
        //{
        //    Console.WriteLine("Враги победили");
        //}

        //static void Double(int num)
        //{
        //    Console.WriteLine($"Удвоение: {num * 2}");

        //}
        //static void Square(int num) { Console.WriteLine($"Квадрат: {num * num}"); }

        //static void ShowMassge(string massage)
        //{
        //    Console.WriteLine($"Massage: {massage}");
        //}
        
    }

    //public class Fruit
    //{
    //    public string Name { get; set; }
    //    public int Quantity { get; set; }
    //}
}

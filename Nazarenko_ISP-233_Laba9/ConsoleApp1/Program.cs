using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathLibrary;


namespace DZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathTools math = new MathTools();

            int sum = math.Add(5, 3);
            int product = math.Multiply(4, 7);

            Console.WriteLine($"Сумма: 5 + 3 = {sum}");
            Console.WriteLine($"Произведение: 4 * 7 = {product}");
        }
    }
}

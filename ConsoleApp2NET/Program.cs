using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2NET
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите вашу высоту(в метрах)");
            double height = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Расстояние до горизонта " + getHorizintLength(height) + "м");
        }

        static double getHorizintLength(double height) {
            const double earthR = 6350000;
            return Math.Sqrt( Math.Pow((earthR + height), 2) - earthR * earthR );
        }
    }
}
//R × arccos(R / (R + h))
//return earthR * Math.Acos( earthR / (earthR + height));

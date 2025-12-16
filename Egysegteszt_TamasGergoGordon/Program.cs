using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Egysegteszt_TamasGergoGordon
{
     public class Rectangle
    {

        
        public static double CalculateArea(double Width, double Height)
        { 
            double area = 0;
            area = Width * Height;

            if (Width<0 || Height<0)
            {
                throw new ArgumentException("Negatív szám nem lehet!");
            }

            return area;
        }

        static void Main(string[] args)
        {

            
            double Width =Convert.ToDouble( Console.ReadLine());
            double Height =Convert.ToDouble( Console.ReadLine());
            double veg = CalculateArea(Width, Height);
            Console.WriteLine();
            Console.WriteLine($"A téglalap egyik oldala: {Width}");
            Console.WriteLine($"A téglalap másik oldala: {Height}");
            Console.WriteLine($"A téglalap területe {veg}");

        }
    }
}

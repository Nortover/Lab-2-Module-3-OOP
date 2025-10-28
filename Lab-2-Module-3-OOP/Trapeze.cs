using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_Module_3_OOP
{
    public class Trapeze
    {
        public string FillColor { get; set; }
        public string BorderColor { get; set; }
        public double BaseA { get; set; }
        public double BaseB { get; set; }
        public double Height { get; set; }

        public Trapeze(string fillColor, string borderColor, double baseA, double baseB, double height)
        {
            FillColor = fillColor;
            BorderColor = borderColor;
            BaseA = baseA;
            BaseB = baseB;
            Height = height;
        }
        public double GetArea()
        {
            return ((BaseA + BaseB) / 2) * Height;
        }

        public double GetPerimeter()
        {
            double side = Math.Sqrt(Math.Pow((BaseA - BaseB) / 2, 2) + Math.Pow(Height, 2));
            return BaseA + BaseB + 2 * side;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Трапеція: A={BaseA}, B={BaseB}, H={Height}, " + $"Площа={GetArea():F2}, Периметр={GetPerimeter():F2}, " + $"Колір={FillColor}, Контур={BorderColor}");
        }
    }
}


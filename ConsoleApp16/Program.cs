using System;

namespace TemperatureConversion
{
    class Program
    {
        
        static void Main(string[] args)
        {
            Celsius c = new Celsius(25);   
            Kelvin k = c;                  

            Console.WriteLine($"Celsius: {c}");
            Console.WriteLine($"Kelvin:  {k}");
        }
    }

   
    public class Kelvin
    {
        public double Degree { get; set; }

        public Kelvin(double degree)
        {
            Degree = degree;
        }

        public override string ToString()
        {
            return $"{Degree} K";
        }
    }

    
    public class Celsius
    {
        public double Degree { get; set; }

        public Celsius(double degree)
        {
            Degree = degree;
        }

       
        public static implicit operator Kelvin(Celsius c)
        {
           
            return new Kelvin(c.Degree + 273);
        }

        public override string ToString()
        {
            return $"{Degree} °C";
        }
    }
}

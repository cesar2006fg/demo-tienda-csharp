using System;

namespace TiendaEscolar
{
    class Program
    {
        static void Main(string[] args)
        {
            CalculadoraImpuestos calculadora = new CalculadoraImpuestos();

            double precioLibro = 250;
            double precioCuaderno = 45;

            Console.WriteLine("=== Tienda Escolar ===");
            Console.WriteLine($"Libro: precio {precioLibro:C} -> total con IVA {calculadora.CalcularTotalLibro(precioLibro):C}");
            Console.WriteLine($"Cuaderno: precio {precioCuaderno:C} -> total con IVA {calculadora.CalcularTotalCuaderno(precioCuaderno):C}");
        }
    }
}

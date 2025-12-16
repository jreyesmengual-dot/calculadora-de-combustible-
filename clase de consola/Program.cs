using System;

namespace Calculadora.Combustible.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine( "Calculadora de Consumo de Combustible\n");

           
            Console.Write("Ingrese los kilómetros recorridos: ");
            decimal kmRecorridos = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Ingrese los litros de combustible consumidos: ");
            decimal litrosConsumidos = Convert.ToDecimal(Console.ReadLine());

           
            decimal consumoLitros = (litrosConsumidos / kmRecorridos) * 100;
            decimal consumoKm = kmRecorridos / litrosConsumidos;

           
            Console.WriteLine("\nResultados");
            Console.WriteLine($"{consumoLitros:N2} Litros / 100 km");
            Console.WriteLine($"{consumoKm:N2} Kilómetros por litro");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}

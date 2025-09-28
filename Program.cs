using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoriaDinamica
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Console.Write("¿Cuántos productos vas a comprar? ");
            int n = int.Parse(Console.ReadLine());

            double[] precios = new double[n];//Asignacion dinamica de memoria

            //Lectura de precios
            for (int i = 0; i < n; i++)
            {
                Console.Write("Precio del producto " + (i + 1) + ": ");
                precios[i] = double.Parse(Console.ReadLine());
            }
            //Calculo del total
            double total = 0;
            foreach (double precio in precios)
            {
                total += precio;
            }
            //Mostrar total
            Console.WriteLine("Total a pagar: $" + total);
        }
    }
    
}

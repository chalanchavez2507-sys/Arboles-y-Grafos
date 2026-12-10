using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. Captura del total de ventas y declaración de arreglos paralelos
        Console.Write("Cantidad de ventas a generar: ");
        int n = int.Parse(Console.ReadLine());

        int[] folios = new int[n];
        string[] descripciones = new string[n];
        Random rnd = new Random();

        // Catálogo base para armar descripciones aleatorias
        string[] conceptos = { "Venta Laptop", "Venta Monitor", "Venta Teclado", "Venta Mouse", "Venta Impresora", "Venta Disco SSD" };

        // 2. Generación aleatoria de folios numéricos y sus descripciones asociadas
        for (int i = 0; i < n; i++)
        {
            folios[i] = rnd.Next(100, 9999);
            descripciones[i] = conceptos[rnd.Next(conceptos.Length)] + $" (${rnd.Next(200, 5000)})";
        }

        // 3. Despliegue de los registros desordenados antes de iniciar el proceso
        Console.WriteLine("\n--- REGISTROS ORIGINALES ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");

        // 4. Búsqueda del folio mayor para saber cuántas cifras (pasadas) requiere el algoritmo
        int max = folios[0];
        for (int i = 1; i < n; i++)
        {
            if (folios[i] > max)
                max = folios[i];
        }

        // 5. Estructuras auxiliares: dos arreglos paralelos de 10 colas (cubetas del 0 al 9)
        Queue<int>[] cubetasFolio = new Queue<int>[10];
        Queue<string>[] cubetasDesc = new Queue<string>[10];
        for (int i = 0; i < 10; i++)
        {
            cubetasFolio[i] = new Queue<int>();
            cubetasDesc[i] = new Queue<string>();
        }

        // 6. Ciclo principal de Radix Sort: 'exp' avanza por unidades (1), decenas (10), centenas (100) y millares (1000)
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            // FASE DE DISTRIBUCIÓN: encola folio y descripción en la misma cubeta según el dígito del folio
            for (int i = 0; i < n; i++)
            {
                int digito = (folios[i] / exp) % 10;
                cubetasFolio[digito].Enqueue(folios[i]);
                cubetasDesc[digito].Enqueue(descripciones[i]);
            }

            // FASE DE RECOLECCIÓN: desencola ambos datos de forma sincronizada de la cubeta 0 a la 9
            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetasFolio[i].Count > 0)
                {
                    folios[k] = cubetasFolio[i].Dequeue();
                    descripciones[k] = cubetasDesc[i].Dequeue();
                    k++;
                }
            }
        }

        // 7. Despliegue de los registros ordenados ascendentemente por número de folio
        Console.WriteLine("\n--- REGISTROS ORDENADOS POR FOLIO ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"Folio: {folios[i]} | {descripciones[i]}");
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1. Selección del modo de entrada de datos (manual o automático)
        Console.Write("1. Capturar numeros | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10; // Tamaño por defecto si se eligen números aleatorios
        if (op == 1)
        {
            Console.Write("Cantidad de numeros a ordenar: ");
            n = int.Parse(Console.ReadLine());
        }

        // 2. Declaración del arreglo principal y del generador aleatorio
        int[] numeros = new int[n];
        Random rnd = new Random();

        // 3. Llenado del arreglo validando que los números capturados no sean negativos
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                // Radix Sort clásico trabaja con dígitos positivos, por eso se valida >= 0
                do
                {
                    Console.Write($"Numero {i + 1} (no negativo): ");
                    numeros[i] = int.Parse(Console.ReadLine());
                } while (numeros[i] < 0);
            }
            else
            {
                numeros[i] = rnd.Next(1, 1000); // Genera enteros positivos de 1 a 3 dígitos
            }
        }

        // 4. Despliegue de la lista desordenada antes de iniciar el proceso
        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        // 5. Búsqueda del valor máximo para saber cuántas pasadas (cifras) se necesitarán
        int max = numeros[0];
        for (int i = 1; i < n; i++)
        {
            if (numeros[i] > max)
                max = numeros[i];
        }

        // 6. Estructura auxiliar: 10 colas (cubetas) para los dígitos del 0 al 9
        Queue<int>[] cubetas = new Queue<int>[10];
        for (int i = 0; i < 10; i++)
            cubetas[i] = new Queue<int>();

        // 7. Ciclo principal de Radix Sort: 'exp' recorre unidades (1), decenas (10), centenas (100)...
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            // FASE DE DISTRIBUCIÓN: envía cada número a la cubeta según su dígito actual
            for (int i = 0; i < n; i++)
            {
                int digito = (numeros[i] / exp) % 10;
                cubetas[digito].Enqueue(numeros[i]);
            }

            // FASE DE RECOLECCIÓN: extrae los números en orden FIFO desde la cubeta 0 hasta la 9
            int k = 0;
            for (int i = 0; i < 10; i++)
            {
                while (cubetas[i].Count > 0)
                {
                    numeros[k++] = cubetas[i].Dequeue();
                }
            }
        }

        // 8. Despliegue del arreglo final completamente ordenado
        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
    }
}

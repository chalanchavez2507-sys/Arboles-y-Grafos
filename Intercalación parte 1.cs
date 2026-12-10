using System;

class Program
{
    static void Main()
    {
        // 1. Captura de tamaño y elementos de la primera lista (ya ordenada)
        Console.Write("Cantidad de elementos de la Lista 1: ");
        int n1 = int.Parse(Console.ReadLine());
        int[] lista1 = new int[n1];

        Console.WriteLine("Capture los numeros de la Lista 1 (en orden ascendente):");
        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista1[idx] = int.Parse(Console.ReadLine());
        }

        // 2. Captura de tamaño y elementos de la segunda lista (ya ordenada)
        Console.Write("\nCantidad de elementos de la Lista 2: ");
        int n2 = int.Parse(Console.ReadLine());
        int[] lista2 = new int[n2];

        Console.WriteLine("Capture los numeros de la Lista 2 (en orden ascendente):");
        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Elemento {idx + 1}: ");
            lista2[idx] = int.Parse(Console.ReadLine());
        }

        // 3. Arreglo destino con capacidad total e inicialización de los tres índices
        int[] resultado = new int[n1 + n2];
        int i = 0; // Índice de recorrido para lista1
        int j = 0; // Índice de recorrido para lista2
        int k = 0; // Índice de inserción para resultado

        // 4. Intercalación: compara los elementos actuales de ambas listas y copia el menor
        while (i < n1 && j < n2)
        {
            if (lista1[i] <= lista2[j])
            {
                resultado[k++] = lista1[i++];
            }
            else
            {
                resultado[k++] = lista2[j++];
            }
        }

        // 5. Vaciado de elementos restantes si la Lista 2 terminó primero
        while (i < n1)
        {
            resultado[k++] = lista1[i++];
        }

        // 6. Vaciado de elementos restantes si la Lista 1 terminó primero
        while (j < n2)
        {
            resultado[k++] = lista2[j++];
        }

        // 7. Despliegue de las dos listas de entrada y la lista final intercalada
        Console.WriteLine("\nLista 1: " + string.Join(", ", lista1));
        Console.WriteLine("Lista 2: " + string.Join(", ", lista2));
        Console.WriteLine("Lista Intercalada: " + string.Join(", ", resultado));
    }
}

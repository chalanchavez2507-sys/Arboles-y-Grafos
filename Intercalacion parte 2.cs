using System;

class Program
{
    // Función auxiliar que ordena un arreglo de forma ascendente usando Burbuja
    static void OrdenarBurbuja(double[] arreglo)
    {
        int n = arreglo.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arreglo[j] > arreglo[j + 1])
                {
                    double aux = arreglo[j];
                    arreglo[j] = arreglo[j + 1];
                    arreglo[j + 1] = aux;
                }
            }
        }
    }

    static void Main()
    {
        // 1. Captura de datos del primer grupo
        Console.Write("Cantidad de calificaciones del Grupo A: ");
        int n1 = int.Parse(Console.ReadLine());
        double[] grupoA = new double[n1];

        for (int idx = 0; idx < n1; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo A): ");
            grupoA[idx] = double.Parse(Console.ReadLine());
        }

        // 2. Captura de datos del segundo grupo
        Console.Write("\nCantidad de calificaciones del Grupo B: ");
        int n2 = int.Parse(Console.ReadLine());
        double[] grupoB = new double[n2];

        for (int idx = 0; idx < n2; idx++)
        {
            Console.Write($"Calificacion {idx + 1} (Grupo B): ");
            grupoB[idx] = double.Parse(Console.ReadLine());
        }

        // 3. Ordenamiento previo (requisito indispensable para poder intercalar)
        OrdenarBurbuja(grupoA);
        OrdenarBurbuja(grupoB);

        // 4. Preparación del arreglo final y los tres índices de recorrido
        double[] consolidada = new double[n1 + n2];
        int i = 0; // Índice para recorrer grupoA
        int j = 0; // Índice para recorrer grupoB
        int k = 0; // Índice para llenar la lista consolidada
        int comparaciones = 0;

        // 5. Proceso de intercalación (fusión lineal mientras ambos grupos tengan elementos)
        while (i < n1 && j < n2)
        {
            comparaciones++; // Registra cada comparación entre elementos de ambos grupos

            // Toma el elemento menor de los dos arreglos y avanza su respectivo índice
            if (grupoA[i] <= grupoB[j])
            {
                consolidada[k++] = grupoA[i++];
            }
            else
            {
                consolidada[k++] = grupoB[j++];
            }
        }

        // 6. Vaciado de elementos sobrantes (solo uno de estos dos ciclos se ejecutará)
        while (i < n1)
            consolidada[k++] = grupoA[i++];

        while (j < n2)
            consolidada[k++] = grupoB[j++];

        // 7. Despliegue de ambos grupos ordenados, la lista final y el conteo de comparaciones
        Console.WriteLine("\nGrupo A ordenado: " + string.Join(", ", grupoA));
        Console.WriteLine("Grupo B ordenado: " + string.Join(", ", grupoB));
        Console.WriteLine("Lista consolidada: " + string.Join(", ", consolidada));
        Console.WriteLine($"Comparaciones en la intercalacion: {comparaciones}");
    }
}

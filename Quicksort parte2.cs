using System;

class Program
{
    // Variables globales para contabilizar las operaciones de rendimiento del algoritmo
    static int comparaciones = 0;
    static int intercambios = 0;

    // Función que ordena los puntajes mayores a la izquierda del pivote y los menores a la derecha
    static int Particion(string[] nombres, int[] puntos, int inicio, int fin)
    {
        int pivote = puntos[fin]; // Toma la última puntuación del subarreglo como pivote
        int i = inicio - 1;       // Índice que marca la frontera de los puntajes mayores o iguales al pivote

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++; // Registra cada comparación realizada contra el pivote

            // Condición ">=" para ordenar de mayor a menor (ranking descendente)
            if (puntos[j] >= pivote)
            {
                i++;

                // Intercambio de puntuaciones usando variable auxiliar
                int auxP = puntos[i];
                puntos[i] = puntos[j];
                puntos[j] = auxP;

                // Intercambio paralelo de nombres para conservar la relación jugador-puntaje
                string auxN = nombres[i];
                nombres[i] = nombres[j];
                nombres[j] = auxN;

                intercambios++; // Contabiliza el intercambio completo del registro
            }
        }

        // Ubica el pivote (tanto puntos como nombre) en su posición definitiva del ranking
        int auxPivP = puntos[i + 1];
        puntos[i + 1] = puntos[fin];
        puntos[fin] = auxPivP;

        string auxPivN = nombres[i + 1];
        nombres[i + 1] = nombres[fin];
        nombres[fin] = auxPivN;

        intercambios++;
        return i + 1; // Devuelve el índice definitivo donde quedó el pivote
    }

    // Función recursiva principal que divide y ordena ambos arreglos paralelos
    static void Quicksort(string[] nombres, int[] puntos, int inicio, int fin)
    {
        // Caso base: continúa dividiendo mientras el segmento tenga al menos 2 participantes
        if (inicio < fin)
        {
            // Coloca el pivote en su puesto del ranking y obtiene su índice
            int indicePivote = Particion(nombres, puntos, inicio, fin);

            // Ordena recursivamente la mitad izquierda (puntajes más altos)
            Quicksort(nombres, puntos, inicio, indicePivote - 1);

            // Ordena recursivamente la mitad derecha (puntajes más bajos)
            Quicksort(nombres, puntos, indicePivote + 1, fin);
        }
    }

    static void Main()
    {
        // 1. Captura del total de participantes y creación de arreglos paralelos
        Console.Write("Cantidad de participantes: ");
        int n = int.Parse(Console.ReadLine());

        string[] nombres = new string[n];
        int[] puntos = new int[n];

        // 2. Llenado de nombres y puntuaciones desde consola
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nombre participante {i + 1}: ");
            nombres[i] = Console.ReadLine();
            Console.Write($"Puntuacion de {nombres[i]}: ");
            puntos[i] = int.Parse(Console.ReadLine());
        }

        // 3. Ejecución de Quicksort sobre todo el rango del arreglo (0 hasta n - 1)
        Quicksort(nombres, puntos, 0, n - 1);

        // 4. Despliegue de la tabla final de posiciones (1er lugar en el índice 0)
        Console.WriteLine("\n--- RANKING DEL TORNEO ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Posicion #{i + 1}: {nombres[i]} - {puntos[i]} pts");
        }

        // 5. Reporte de métricas de eficiencia (comparaciones e intercambios totales)
        Console.WriteLine($"\nComparaciones: {comparaciones} | Intercambios: {intercambios}");
    }
}

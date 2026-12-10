using System;

class Program
{
    // Variables globales para contabilizar el rendimiento del algoritmo
    static int comparaciones = 0;
    static int llamadas = 0;

    // Función que acomoda los elementos menores a la izquierda del pivote y los mayores a la derecha
    static int Particion(int[] arreglo, int inicio, int fin)
    {
        int pivote = arreglo[fin]; // Toma el último elemento del subarreglo como pivote
        int i = inicio - 1;        // Índice que marca la frontera de los elementos menores al pivote

        for (int j = inicio; j < fin; j++)
        {
            comparaciones++; // Registra cada comparación realizada contra el pivote

            // Si el elemento actual es menor o igual al pivote, lo mueve hacia la zona izquierda
            if (arreglo[j] <= pivote)
            {
                i++;
                int aux = arreglo[i];
                arreglo[i] = arreglo[j];
                arreglo[j] = aux;
            }
        }

        // Coloca el pivote en su posición definitiva (justo después del último elemento menor)
        int auxPivote = arreglo[i + 1];
        arreglo[i + 1] = arreglo[fin];
        arreglo[fin] = auxPivote;

        return i + 1; // Devuelve el índice exacto donde quedó ubicado el pivote
    }

    // Función recursiva principal que aplica la estrategia "divide y vencerás"
    static void Quicksort(int[] arreglo, int inicio, int fin)
    {
        llamadas++; // Contabiliza cada ejecución de la función recursiva

        // Caso base: continúa dividiendo mientras el subarreglo tenga al menos 2 elementos
        if (inicio < fin)
        {
            // Obtiene la posición final del pivote y divide el arreglo en dos mitades
            int indicePivote = Particion(arreglo, inicio, fin);

            // Ordena recursivamente la sublista izquierda (menores al pivote)
            Quicksort(arreglo, inicio, indicePivote - 1);

            // Ordena recursivamente la sublista derecha (mayores al pivote)
            Quicksort(arreglo, indicePivote + 1, fin);
        }
    }

    static void Main()
    {
        // 1. Declaración del arreglo fijo de 20 elementos y generador aleatorio
        int[] numeros = new int[20];
        Random rnd = new Random();

        // 2. Selección del modo de entrada de datos (manual o automático)
        Console.Write("1. Capturar 20 numeros | 2. Generar 20 aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        // 3. Llenado del arreglo según la opción elegida
        for (int i = 0; i < 20; i++)
        {
            if (op == 1)
            {
                Console.Write($"Numero {i + 1}: ");
                numeros[i] = int.Parse(Console.ReadLine());
            }
            else
            {
                numeros[i] = rnd.Next(1, 101); // Genera un entero aleatorio entre 1 y 100
            }
        }

        // 4. Despliegue de la lista desordenada antes de iniciar el proceso
        Console.WriteLine("\nLista original: " + string.Join(", ", numeros));

        // 5. Llamada inicial a Quicksort abarcando desde el índice 0 hasta el último elemento (19)
        Quicksort(numeros, 0, numeros.Length - 1);

        // 6. Despliegue de la lista ordenada y las métricas de ejecución
        Console.WriteLine("Lista ordenada: " + string.Join(", ", numeros));
        Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
        Console.WriteLine($"Llamadas recursivas: {llamadas}");
    }
}

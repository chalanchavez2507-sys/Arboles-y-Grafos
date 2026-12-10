using System;

class Program
{
    static void Main()
    {
        // 1. Selección del modo de entrada de datos (manual o automático)
        Console.Write("1. Capturar tiempos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 10; // Cantidad por defecto si se eligen datos aleatorios
        if (op == 1)
        {
            Console.Write("Cantidad de tiempos: ");
            n = int.Parse(Console.ReadLine());
        }

        // 2. Declaración del arreglo de tiempos en milisegundos y del generador aleatorio
        double[] tiempos = new double[n];
        Random rnd = new Random();

        // 3. Llenado del arreglo según la opción elegida
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                Console.Write($"Tiempo {i + 1} (ms): ");
                tiempos[i] = double.Parse(Console.ReadLine());
            }
            else
            {
                // Genera un tiempo aleatorio entre 10.00 y 510.00 ms con 2 decimales
                tiempos[i] = Math.Round(rnd.NextDouble() * 500 + 10, 2);
            }
        }

        // 4. Despliegue de la lista desordenada antes de iniciar el proceso
        Console.WriteLine("\nLista original: " + string.Join(", ", tiempos));

        // Contadores para analizar la eficiencia del algoritmo
        int comparaciones = 0;
        int movimientos = 0;

        // 5. Algoritmo ShellSort: reduce el tamaño del salto (gap) a la mitad en cada pasada
        for (int gap = n / 2; gap > 0; gap /= 2)
        {
            // Recorre los elementos a partir del índice marcado por el salto actual
            for (int i = gap; i < n; i++)
            {
                double aux = tiempos[i]; // Respalda el tiempo actual a reubicar
                int j = i;

                // Compara y desplaza hacia adelante los elementos separados por 'gap' que sean mayores
                while (j >= gap)
                {
                    comparaciones++; // Registra cada comparación realizada

                    if (tiempos[j - gap] > aux)
                    {
                        tiempos[j] = tiempos[j - gap];
                        movimientos++; // Registra cada desplazamiento dentro del arreglo
                        j -= gap;
                    }
                    else
                    {
                        // Si el elemento anterior ya es menor o igual, detiene el retroceso
                        break;
                    }
                }

                // Inserta el tiempo respaldado en su posición ordenada dentro de la sublista
                tiempos[j] = aux;
            }

            // 6. Muestra el avance parcial del arreglo al terminar cada salto (gap)
            Console.WriteLine($"Con gap = {gap}: " + string.Join(", ", tiempos));
        }

        // 7. Despliegue de la lista final ordenada y las métricas de rendimiento
        Console.WriteLine("\nLista ordenada: " + string.Join(", ", tiempos));
        Console.WriteLine($"Comparaciones: {comparaciones} | Movimientos: {movimientos}");
    }
}

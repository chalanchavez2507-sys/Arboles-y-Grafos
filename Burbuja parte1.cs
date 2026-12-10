using System;

class Program
{
    static void Main()
    {
        // 1. Selección del modo de entrada de datos (manual o automático)
        Console.Write("1. Capturar alumnos | 2. Generar aleatorios: ");
        int op = int.Parse(Console.ReadLine());

        int n = 6; // Cantidad por defecto si se eligen datos aleatorios
        if (op == 1)
        {
            Console.Write("Cantidad de alumnos: ");
            n = int.Parse(Console.ReadLine());
        }

        // 2. Declaración de arreglos paralelos para mantener la relación nombre-calificación
        string[] nombres = new string[n];
        double[] calif = new double[n];
        Random rnd = new Random();

        // 3. Llenado de los arreglos según la opción elegida
        for (int i = 0; i < n; i++)
        {
            if (op == 1)
            {
                Console.Write($"Nombre {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Calificacion {i + 1}: ");
                calif[i] = double.Parse(Console.ReadLine());
            }
            else
            {
                nombres[i] = "Alumno_" + (i + 1);
                // Genera una calificación aleatoria entre 5.0 y 10.0 con un decimal
                calif[i] = Math.Round(rnd.NextDouble() * 5 + 5, 1);
            }
        }

        // 4. Selección del criterio de ordenamiento (ascendente o descendente)
        Console.Write("Orden (1. Menor a mayor | 2. Mayor a menor): ");
        int orden = int.Parse(Console.ReadLine());

        // 5. Impresión de los datos antes de ser ordenados
        Console.WriteLine("\n--- LISTA ORIGINAL ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        // Contadores para medir la eficiencia del algoritmo
        int comp = 0, inter = 0;

        // 6. Algoritmo de ordenamiento Burbuja (Bubble Sort)
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                comp++; // Se contabiliza cada comparación realizada

                // Evalúa si debe intercambiar según el orden ascendente (1) o descendente (2)
                bool condicion = (orden == 1) ? (calif[j] > calif[j + 1]) : (calif[j] < calif[j + 1]);

                if (condicion)
                {
                    // Intercambio de calificaciones usando variable auxiliar
                    double auxCalif = calif[j];
                    calif[j] = calif[j + 1];
                    calif[j + 1] = auxCalif;

                    // Intercambio paralelo de nombres para no perder la correspondencia
                    string auxNom = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNom;

                    inter++; // Se contabiliza cada intercambio exitoso
                }
            }
        }

        // 7. Impresión de la lista ordenada y las métricas de rendimiento
        Console.WriteLine("\n--- LISTA ORDENADA ---");
        for (int i = 0; i < n; i++)
            Console.WriteLine($"{nombres[i]}: {calif[i]}");

        Console.WriteLine($"\nComparaciones: {comp} | Intercambios: {inter}");
    }
}

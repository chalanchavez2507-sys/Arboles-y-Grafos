using System;

class Program
{
    static void Main()
    {
        string repetir;

        // 1. Ciclo principal que permite repetir toda la ejecución con nuevos datos
        do
        {
            // 2. Validación de entrada: exige capturar al menos 15 matrículas
            int n = 0;
            while (n < 15)
            {
                Console.Write("Cantidad de matriculas a capturar (minimo 15): ");
                n = int.Parse(Console.ReadLine());
            }

            // 3. Creación y llenado del arreglo de matrículas desde consola
            int[] matriculas = new int[n];

            for (int i = 0; i < n; i++)
            {
                Console.Write($"Matricula {i + 1}: ");
                matriculas[i] = int.Parse(Console.ReadLine());
            }

            // 4. Algoritmo ShellSort: inicia con saltos (gap) de la mitad del arreglo y los reduce a la mitad en cada pasada
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                // Recorre los elementos a partir de la posición del salto actual
                for (int i = gap; i < n; i++)
                {
                    int aux = matriculas[i]; // Guarda temporalmente el valor a reubicar
                    int j = i;

                    // Desplaza hacia adelante los elementos separados por 'gap' que sean mayores que 'aux'
                    while (j >= gap && matriculas[j - gap] > aux)
                    {
                        matriculas[j] = matriculas[j - gap];
                        j -= gap;
                    }

                    // Inserta el valor guardado en su posición ordenada dentro de esa sublista
                    matriculas[j] = aux;
                }
            }

            // 5. Despliegue de las matrículas ordenadas de menor a mayor
            Console.WriteLine("\n--- MATRICULAS ORDENADAS (ASCENDENTE) ---");
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"{i + 1}. {matriculas[i]}");
            }

            // 6. Consulta al usuario para reiniciar o finalizar el programa
            Console.Write("\n¿Desea repetir el proceso con otros datos? (s/n): ");
            repetir = Console.ReadLine().ToLower();
            Console.WriteLine();

        } while (repetir == "s");
    }
}

using System;
using System.IO;

class Program
{
    // Función auxiliar que extrae el número de operación (primera columna del CSV)
    static int ObtenerOperacion(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        // 1. Definición de rutas para el archivo principal y los dos archivos auxiliares
        string archivoPrincipal = "transacciones.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        // 2. Configuración del tamaño del archivo y generación aleatoria de transacciones
        Console.Write("Cantidad de transacciones a generar: ");
        int n = int.Parse(Console.ReadLine());

        Random rnd = new Random();
        string[] tipos = { "Deposito", "Retiro", "Transferencia", "Pago" };

        using (StreamWriter sw = new StreamWriter(archivoPrincipal))
        {
            for (int i = 0; i < n; i++)
            {
                int numOp = rnd.Next(1000, 9999);
                string tipo = tipos[rnd.Next(tipos.Length)];
                int monto = rnd.Next(100, 10000);
                sw.WriteLine($"{numOp},{tipo},${monto}");
            }
        }

        // 3. Despliegue del archivo desordenado antes de iniciar el proceso
        Console.WriteLine("\n--- TRANSACCIONES ORIGINALES ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        // Contadores de rendimiento para medir pasadas y operaciones de lectura/escritura
        int pasadas = 0;
        int registrosProcesados = 0;

        // 4. Ciclo principal de Mezcla Directa: el tamaño de bloque se duplica en cada pasada (1, 2, 4, 8...)
        for (int tamCorrida = 1; tamCorrida < n; tamCorrida *= 2)
        {
            pasadas++;

            // 5. FASE DE DISTRIBUCIÓN: reparte segmentos alternados hacia aux1 y aux2
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                int contador = 0;
                string linea;

                while ((linea = sr.ReadLine()) != null)
                {
                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    registrosProcesados++;
                    contador++;

                    // Al completar un bloque de tamaño 'tamCorrida', cambia al otro archivo auxiliar
                    if (contador == tamCorrida)
                    {
                        haciaAux1 = !haciaAux1;
                        contador = 0;
                    }
                }
            }

            // 6. FASE DE MEZCLA: fusiona pares de bloques ordenados de aux1 y aux2 hacia el archivo principal
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string linea1 = sr1.ReadLine();
                string linea2 = sr2.ReadLine();

                while (linea1 != null || linea2 != null)
                {
                    int c1 = 0, c2 = 0; // Contadores de registros leídos dentro del bloque actual

                    // Intercala registros mientras ambos bloques tengan elementos disponibles
                    while (c1 < tamCorrida && c2 < tamCorrida && linea1 != null && linea2 != null)
                    {
                        if (ObtenerOperacion(linea1) <= ObtenerOperacion(linea2))
                        {
                            sw.WriteLine(linea1);
                            linea1 = sr1.ReadLine();
                            c1++;
                        }
                        else
                        {
                            sw.WriteLine(linea2);
                            linea2 = sr2.ReadLine();
                            c2++;
                        }
                        registrosProcesados++;
                    }

                    // Vacia los registros sobrantes del bloque en aux1 si aux2 terminó primero
                    while (c1 < tamCorrida && linea1 != null)
                    {
                        sw.WriteLine(linea1);
                        linea1 = sr1.ReadLine();
                        c1++;
                        registrosProcesados++;
                    }

                    // Vacia los registros sobrantes del bloque en aux2 si aux1 terminó primero
                    while (c2 < tamCorrida && linea2 != null)
                    {
                        sw.WriteLine(linea2);
                        linea2 = sr2.ReadLine();
                        c2++;
                        registrosProcesados++;
                    }
                }
            }
        }

        // 7. Despliegue del archivo final ordenado y reporte de estadísticas
        Console.WriteLine("\n--- TRANSACCIONES ORDENADAS POR NUMERO DE OPERACION ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        Console.WriteLine($"\nPasadas realizadas: {pasadas}");
        Console.WriteLine($"Total de registros procesados (lectura/escritura en fases): {registrosProcesados}");
    }
}

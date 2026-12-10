using System;
using System.IO;

class Program
{
    // Función auxiliar que separa la línea CSV por comas y extrae la matrícula (clave numérica)
    static int ObtenerClave(string linea)
    {
        string[] partes = linea.Split(',');
        return int.Parse(partes[0]);
    }

    static void Main()
    {
        // 1. Definición de nombres para el archivo principal y los dos archivos auxiliares
        string archivoPrincipal = "alumnos.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        // 2. Creación de datos de prueba en formato CSV (Matricula,Nombre,Promedio)
        string[] registrosIniciales = {
            "202305,Ana Lopez,8.9",
            "202301,Luis Perez,9.2",
            "202308,Carla Ruiz,7.8",
            "202303,Mario Diaz,9.5",
            "202306,Sofia Cruz,8.4",
            "202302,Jorge Soto,7.5",
            "202307,Elena Mora,9.0",
            "202304,Diego Vega,8.1"
        };

        // Escribe los registros desordenados en el archivo físico en disco
        File.WriteAllLines(archivoPrincipal, registrosIniciales);
        int n = registrosIniciales.Length;

        // 3. Despliegue del contenido original antes de iniciar el ordenamiento externo
        Console.WriteLine("--- ARCHIVO ORIGINAL (alumnos.csv) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        // 4. Ciclo iterativo de Mezcla Directa: duplica el tamaño de bloque en cada pasada (1, 2, 4...)
        for (int tamBloque = 1; tamBloque < n; tamBloque *= 2)
        {
            // 5. FASE DE DISTRIBUCIÓN: reparte bloques alternados hacia aux1 y aux2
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

                    contador++;
                    // Al completar un bloque de tamaño 'tamBloque', alterna al otro archivo auxiliar
                    if (contador == tamBloque)
                    {
                        haciaAux1 = !haciaAux1;
                        contador = 0;
                    }
                }
            }

            // 6. FASE DE MEZCLA: fusiona pares de bloques ordenados de aux1 y aux2 al archivo principal
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string linea1 = sr1.ReadLine();
                string linea2 = sr2.ReadLine();

                while (linea1 != null || linea2 != null)
                {
                    int leidos1 = 0, leidos2 = 0; // Llevan la cuenta de registros leídos por bloque

                    // Intercala registros ordenadamente mientras ambos bloques tengan elementos
                    while (leidos1 < tamBloque && leidos2 < tamBloque && linea1 != null && linea2 != null)
                    {
                        if (ObtenerClave(linea1) <= ObtenerClave(linea2))
                        {
                            sw.WriteLine(linea1);
                            linea1 = sr1.ReadLine();
                            leidos1++;
                        }
                        else
                        {
                            sw.WriteLine(linea2);
                            linea2 = sr2.ReadLine();
                            leidos2++;
                        }
                    }

                    // Vacia los elementos restantes del bloque de aux1 si aux2 terminó primero
                    while (leidos1 < tamBloque && linea1 != null)
                    {
                        sw.WriteLine(linea1);
                        linea1 = sr1.ReadLine();
                        leidos1++;
                    }

                    // Vacia los elementos restantes del bloque de aux2 si aux1 terminó primero
                    while (leidos2 < tamBloque && linea2 != null)
                    {
                        sw.WriteLine(linea2);
                        linea2 = sr2.ReadLine();
                        leidos2++;
                    }
                }
            }

using System;
using System.IO;

class Program
{
    // Función auxiliar que extrae la fecha normalizada (YYYYMMDD) antes de la coma y la convierte a entero
    static int ObtenerFecha(string linea)
    {
        return int.Parse(linea.Split(',')[0]);
    }

    static void Main()
    {
        // 1. Definición de rutas para el archivo principal de bitácora y los dos archivos auxiliares
        string archivoPrincipal = "bitacora.csv";
        string aux1 = "aux1.csv";
        string aux2 = "aux2.csv";

        // 2. Creación de registros de prueba con formato YYYYMMDD,Evento (contiene 3 corridas naturales)
        string[] registrosIniciales = {
            "20260310,Inicio de servidor",
            "20260312,Conexion de usuario admin",
            "20260315,Respaldo completado",
            "20260301,Actualizacion de sistema",
            "20260305,Error de lectura en disco",
            "20260308,Reinicio automatico",
            "20260302,Verificacion de red",
            "20260318,Cierre de sesion"
        };

        // Escribe los registros iniciales en el archivo físico en disco
        File.WriteAllLines(archivoPrincipal, registrosIniciales);

        // 3. Despliegue de la bitácora desordenada antes de iniciar el proceso
        Console.WriteLine("--- BITACORA ORIGINAL (YYYYMMDD, Evento) ---");
        foreach (string linea in File.ReadAllLines(archivoPrincipal))
            Console.WriteLine(linea);

        int pasadas = 0;
        bool ordenado = false;

        // 4. Ciclo principal: repite distribución y fusión hasta consolidar una sola corrida ascendente
        while (!ordenado)
        {
            int corridas = 1; // Contador de segmentos cronológicos detectados en la pasada

            // 5. FASE DE DISTRIBUCIÓN: separa las corridas naturales alternándolas entre aux1 y aux2
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                string linea = sr.ReadLine();
                int anterior = ObtenerFecha(linea);
                sw1.WriteLine(linea);

                while ((linea = sr.ReadLine()) != null)
                {
                    int actual = ObtenerFecha(linea);

                    // Si la fecha actual es menor a la anterior, se rompe el orden y cambia de archivo auxiliar
                    if (actual < anterior)
                    {
                        haciaAux1 = !haciaAux1;
                        corridas++;
                    }

                    if (haciaAux1) sw1.WriteLine(linea);
                    else sw2.WriteLine(linea);

                    anterior = actual;
                }
            }

            // Reporta cuántas secuencias ascendentes naturales encontró en esta revisión
            Console.WriteLine($"\nCorridas detectadas en pasada {pasadas + 1}: {corridas}");

            // 6. Condición de paro: si solo hay 1 corrida, toda la bitácora ya quedó ordenada
            if (corridas == 1)
            {
                ordenado = true;
                break;
            }

            pasadas++; // Incrementa el contador de pasadas de fusión

            // 7. FASE DE MEZCLA: fusiona pares de corridas de aux1 y aux2 hacia el archivo principal
            using (StreamReader sr1 = new StreamReader(aux1))
            using (StreamReader sr2 = new StreamReader(aux2))
            using (StreamWriter sw = new StreamWriter(archivoPrincipal))
            {
                string l1 = sr1.ReadLine();
                string l2 = sr2.ReadLine();

                while (l1 != null || l2 != null)
                {
                    bool finCorrida1 = (l1 == null);
                    bool finCorrida2 = (l2 == null);

                    // Intercala registros cronológicamente mientras ninguna de las dos corridas activas termine
                    while (!finCorrida1 && !finCorrida2)
                    {
                        int f1 = ObtenerFecha(l1);
                        int f2 = ObtenerFecha(l2);

                        if (f1 <= f2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            // Si se termina el archivo o la siguiente fecha retrocede, terminó la corrida en aux1
                            if (l1 == null || ObtenerFecha(l1) < f1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            // Si se termina el archivo o la siguiente fecha retrocede, terminó la corrida en aux2
                            if (l2 == null || ObtenerFecha(l2) < f2)
                                finCorrida2 = true;
                        }
                    }

                    // Vacia los registros restantes de la corrida activa en aux1 si aux2 terminó primero
                    while (!finCorrida1)
                    {
                        int f1 = ObtenerFecha(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || ObtenerFecha(l1) < f1)
                            finCorrida1 = true;
                    }

                    // Vacia los registros restantes de la corrida activa en aux2 si aux1 terminó primero
                    while (!finCorrida2)
                    {
                        int f2 = ObtenerFecha(l2);
                        sw.WriteLine(l2);
                        l2 = sr2.ReadLine();
                        if (l2 == null || ObtenerFecha(l2) < f2)
                            finCorrida2 = true;
                    }
                }
            }
        }

        // 8. Despliegue de la bitácora ordenada cronológicamente y reporte total de pasadas
        Console.WriteLine("\n--- BITACORA ORDENADA POR FECHA ---");
        foreach (string linea in File.ReadAllLines(archivo

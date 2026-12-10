using System;
using System.IO;

class Program
{
    static void Main()
    {
        // 1. Definición de rutas para el archivo principal y los dos archivos auxiliares
        string archivoPrincipal = "calificaciones.txt";
        string aux1 = "aux1.txt";
        string aux2 = "aux2.txt";

        // 2. Creación del archivo inicial con secuencias parcialmente ordenadas (3 corridas naturales)
        string[] datosIniciales = { "7.0", "8.2", "9.5", "6.5", "7.8", "8.0", "9.1", "6.0", "8.5", "10.0" };
        File.WriteAllLines(archivoPrincipal, datosIniciales);

        // 3. Despliegue del contenido original antes de ordenar
        Console.WriteLine("Archivo original: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));

        int pasadas = 0;
        bool ordenado = false;

        // 4. Ciclo principal: repite distribución y fusión hasta que exista una única corrida ordenada
        while (!ordenado)
        {
            int corridas = 1; // Contador de tramos ascendentes detectados

            // 5. FASE DE DISTRIBUCIÓN: separa las corridas naturales de forma alternada en aux1 y aux2
            using (StreamReader sr = new StreamReader(archivoPrincipal))
            using (StreamWriter sw1 = new StreamWriter(aux1))
            using (StreamWriter sw2 = new StreamWriter(aux2))
            {
                bool haciaAux1 = true;
                string linea = sr.ReadLine();
                double anterior = double.Parse(linea);
                sw1.WriteLine(linea);

                while ((linea = sr.ReadLine()) != null)
                {
                    double actual = double.Parse(linea);

                    // Si el número actual es menor al anterior, terminó la corrida y se alterna de archivo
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

            // 6. Condición de paro: si solo se detectó 1 corrida, todo el archivo ya está ordenado
            if (corridas == 1)
            {
                ordenado = true;
                break;
            }

            pasadas++; // Se contabiliza una nueva pasada de fusión

            // 7. FASE DE MEZCLA: fusiona una corrida de aux1 con una de aux2 hacia el archivo principal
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

                    // Intercala elementos mientras ninguna de las dos corridas activas haya terminado
                    while (!finCorrida1 && !finCorrida2)
                    {
                        double v1 = double.Parse(l1);
                        double v2 = double.Parse(l2);

                        if (v1 <= v2)
                        {
                            sw.WriteLine(l1);
                            l1 = sr1.ReadLine();
                            // Si se acaba el archivo o baja el valor, terminó la corrida actual de aux1
                            if (l1 == null || double.Parse(l1) < v1)
                                finCorrida1 = true;
                        }
                        else
                        {
                            sw.WriteLine(l2);
                            l2 = sr2.ReadLine();
                            // Si se acaba el archivo o baja el valor, terminó la corrida actual de aux2
                            if (l2 == null || double.Parse(l2) < v2)
                                finCorrida2 = true;
                        }
                    }

                    // Vacia el resto de la corrida activa en aux1 si la de aux2 terminó primero
                    while (!finCorrida1)
                    {
                        double v1 = double.Parse(l1);
                        sw.WriteLine(l1);
                        l1 = sr1.ReadLine();
                        if (l1 == null || double.Parse(l1) < v1)
                            finCorrida1 = true;
                    }

                    // Vacia el resto de la corrida activa en aux2 si la de aux1 terminó primero
                    while (!finCorrida2)
                    {
                        double v2 = double.Parse(l2);
                        sw.WriteLine(l2);
                        l2 = sr2.ReadLine();
                        if (l2 == null || double.Parse(l2) < v2)
                            finCorrida2 = true;
                    }
                }
            }
        }

        // 8. Despliegue del archivo final ordenado y total de pasadas requeridas
        Console.WriteLine("Archivo ordenado: " + string.Join(", ", File.ReadAllLines(archivoPrincipal)));
        Console.WriteLine($"Pasadas necesarias: {pasadas}");
    }
}

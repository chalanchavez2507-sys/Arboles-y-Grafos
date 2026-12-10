using System;

class Program
{
    static void Main()
    {
        // 1. Declaración e inicialización de arreglos paralelos con 10 productos por defecto
        string[] nombres = { "Laptop", "Mouse", "Teclado", "Monitor", "Audifonos", "Webcam", "USB 64GB", "Silla", "Microfono", "Tapete" };
        double[] precios = { 15500.0, 250.5, 680.0, 4200.0, 890.0, 1150.0, 180.0, 3800.0, 1400.0, 120.0 };

        // 2. Opción para capturar los datos manualmente o usar los precargados
        Console.Write("¿Desea ingresar los 10 productos manualmente? (s/n): ");
        string op = Console.ReadLine().ToLower();

        if (op == "s")
        {
            // Sobrescribe ambos arreglos con los datos ingresados por el usuario
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Nombre del producto {i + 1}: ");
                nombres[i] = Console.ReadLine();
                Console.Write($"Precio del producto {i + 1}: ");
                precios[i] = double.Parse(Console.ReadLine());
            }
        }

        int n = precios.Length;

        // 3. Ordenamiento ascendente (menor a mayor) mediante el método Burbuja
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                // Compara precios adyacentes; si el actual es mayor que el siguiente, intercambia
                if (precios[j] > precios[j + 1])
                {
                    // Intercambio del precio usando una variable auxiliar
                    double auxPrecio = precios[j];
                    precios[j] = precios[j + 1];
                    precios[j + 1] = auxPrecio;

                    // Intercambio paralelo del nombre para mantener la correspondencia producto-precio
                    string auxNombre = nombres[j];
                    nombres[j] = nombres[j + 1];
                    nombres[j + 1] = auxNombre;
                }
            }
        }

        // 4. Despliegue del inventario ya ordenado
        Console.WriteLine("\n--- INVENTARIO ORDENADO (MENOR A MAYOR) ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"{nombres[i]} -> ${precios[i]}");
        }

        // 5. Consulta directa de los extremos del arreglo ordenado (índice 0 y índice n-1)
        Console.Write("\nBuscar producto (1. Mas barato | 2. Mas caro): ");
        int buscar = int.Parse(Console.ReadLine());

        if (buscar == 1)
            Console.WriteLine($"Mas barato: {nombres[0]} (${precios[0]})");
        else if (buscar == 2)
            Console.WriteLine($"Mas caro: {nombres[n - 1]} (${precios[n - 1]})");
    }
}

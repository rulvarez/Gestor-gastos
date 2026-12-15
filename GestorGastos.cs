using System;
using System.Collections.Generic;

static class GestorGastos
{
    public static void Ejecutar()
    {
        List<Gasto> listaGastos = new List<Gasto>();
        int opcion;

        do
        {
            Console.WriteLine("\n--- Gestor de Gastos ---\n");
            Console.WriteLine("1. Añadir gasto.");
            Console.WriteLine("2. Consultar gastos");
            Console.WriteLine("3. Ver total");
            Console.WriteLine("4. Salir");
            Console.Write("\nElige una opción: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    AnadirGasto(listaGastos);
                    break;

                case 2:
                    ConsultarGastos(listaGastos);
                    break;

                case 3:
                    TotalGastos(listaGastos);
                    break;

                case 4:
                    Console.WriteLine("\nSaliendo del programa...");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida");
                    break;
            }
        }
        while (opcion != 4);
    }

    private static int siguienteId = 1;

    public static void AnadirGasto(List<Gasto> listaGastos)
    {

        Console.Write("\nConcepto: ");
        string concepto = Console.ReadLine() ?? "";

        Console.Write("Categoría: ");
        string categoria = Console.ReadLine() ?? "";

        Console.Write("Importe: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal importe) && importe > 0m)
        {
            listaGastos.Add(new Gasto(concepto, importe, categoria, siguienteId));
            siguienteId++;

            Console.WriteLine("\nGasto añadido correctamente");
        }
        else
            Console.WriteLine("Importe no válido");
    }

    public static void ConsultarGastos(List<Gasto> listaGastos)
    {
        Console.WriteLine("\n--- Mostrando Gastos ---");

        if (listaGastos.Count == 0)
        {
            Console.WriteLine("Aún no hay ningún gasto que mostrar");
        }

        foreach (Gasto gasto in listaGastos)
        {
            Console.WriteLine($"{gasto}");
        }
    }

    public static void TotalGastos(List<Gasto> listaGastos)
    {
        decimal total = 0m;

        foreach (Gasto gasto in listaGastos)
        {
            total += gasto.Importe;
        }

        Console.WriteLine($"\nTotal gastado: {total:C}");
    }

}
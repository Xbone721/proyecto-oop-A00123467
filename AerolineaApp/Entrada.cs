using System.Globalization;

namespace AerolineaApp;

// Valida lo que escribe el usuario
public static class Entrada
{
    // Lee una linea; si la entrada se cierra, termina el programa
    private static string Leer(string mensaje)
    {
        Console.Write(mensaje);
        string? linea = Console.ReadLine();
        if (linea == null) Environment.Exit(0);
        return linea.Trim();
    }

    // No permite campos vacios ni textos muy largos
    public static string Texto(string mensaje, int maximo = 50)
    {
        while (true)
        {
            string valor = Leer(mensaje);
            if (valor.Length == 0)
                Console.WriteLine("El campo no puede estar vacio.");
            else if (valor.Length > maximo)
                Console.WriteLine($"Maximo {maximo} caracteres.");
            else
                return valor;
        }
    }

    // Solo enteros positivos
    public static int Entero(string mensaje)
    {
        while (true)
        {
            if (int.TryParse(Leer(mensaje), out int numero) && numero > 0)
                return numero;
            Console.WriteLine("Numero invalido. Escriba un entero mayor que 0.");
        }
    }

    // Decimales positivos, usando punto (ej. 250.50)
    public static decimal Decimal(string mensaje)
    {
        while (true)
        {
            if (decimal.TryParse(Leer(mensaje), NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal numero)
                && numero > 0 && numero < 100000000)
                return numero;
            Console.WriteLine("Monto invalido. Ejemplo: 250.50");
        }
    }

    // Fecha en formato AAAA-MM-DD
    public static DateOnly Fecha(string mensaje)
    {
        while (true)
        {
            if (DateOnly.TryParseExact(Leer(mensaje), "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly fecha))
                return fecha;
            Console.WriteLine("Fecha invalida. Formato: AAAA-MM-DD");
        }
    }

    // Menu corto para elegir el estado del vuelo
    public static string Estado()
    {
        while (true)
        {
            switch (Leer("Estado (1. Programado, 2. Completado, 3. Cancelado): "))
            {
                case "1": return "Programado";
                case "2": return "Completado";
                case "3": return "Cancelado";
                default: Console.WriteLine("Opcion invalida."); break;
            }
        }
    }

    // Confirmacion S/N
    public static bool Confirmar(string mensaje)
    {
        return Leer(mensaje + " (S/N): ").Equals("S", StringComparison.OrdinalIgnoreCase);
    }
}

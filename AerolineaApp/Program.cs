using AerolineaApp;
using Npgsql;

// La contrasena se pide al iniciar para no publicarla en GitHub
string clave = Entrada.Texto("Contrasena de PostgreSQL: ", 100);

var datos = new NpgsqlConnectionStringBuilder
{
    Host = "localhost",
    Port = 5432,
    Database = "aerolinea",
    Username = "postgres",
    Password = clave
};

var repositorio = new VueloRepositorio(datos.ConnectionString);
string opcion;

// El menu se repite hasta elegir 0
do
{
    Console.WriteLine();
    Console.WriteLine("===== SISTEMA AEROLINEA =====");
    Console.WriteLine("1. Listar vuelos");
    Console.WriteLine("2. Buscar vuelos por destino");
    Console.WriteLine("3. Ver reservas (JOIN)");
    Console.WriteLine("4. Estadisticas por destino");
    Console.WriteLine("5. Agregar vuelo");
    Console.WriteLine("6. Actualizar vuelo");
    Console.WriteLine("7. Eliminar vuelo");
    Console.WriteLine("0. Salir");
    opcion = Entrada.Texto("Opcion: ");
    Console.WriteLine();

    // Los errores se capturan para que el programa no se cierre
    try
    {
        switch (opcion)
        {
            case "1":
                repositorio.Listar();
                break;
            case "2":
                repositorio.BuscarPorDestino(Entrada.Texto("Destino: "));
                break;
            case "3":
                repositorio.ListarReservas();
                break;
            case "4":
                repositorio.Estadisticas();
                break;
            case "5":
                AgregarVuelo();
                break;
            case "6":
                ActualizarVuelo();
                break;
            case "7":
                EliminarVuelo();
                break;
            case "0":
                Console.WriteLine("Hasta luego.");
                break;
            default:
                Console.WriteLine("Opcion invalida.");
                break;
        }
    }
    catch (PostgresException ex)
    {
        // Errores que devuelve PostgreSQL, segun su codigo
        string mensaje = ex.SqlState switch
        {
            PostgresErrorCodes.UniqueViolation => "Ya existe un registro con ese codigo.",
            PostgresErrorCodes.ForeignKeyViolation => "Operacion no permitida: el avion no existe o el vuelo tiene reservas.",
            PostgresErrorCodes.CheckViolation => "Un dato no cumple las reglas (ej. origen igual a destino).",
            _ => ex.MessageText
        };
        Console.WriteLine("Error: " + mensaje);
    }
    catch (NpgsqlException ex)
    {
        // Errores de conexion
        Console.WriteLine("No se pudo conectar a la base de datos: " + ex.Message);
    }
} while (opcion != "0");

void AgregarVuelo()
{
    repositorio.ListarAviones();
    int idAvion = Entrada.Entero("ID del avion: ");
    string codigo = Entrada.Texto("Codigo (ej. AV700): ", 10).ToUpper();
    string origen = Entrada.Texto("Origen: ");
    string destino = Entrada.Texto("Destino: ");
    DateOnly fecha = Entrada.Fecha("Fecha (AAAA-MM-DD): ");
    decimal precio = Entrada.Decimal("Precio: ");

    repositorio.Agregar(codigo, origen, destino, fecha, precio, idAvion);
    Console.WriteLine("Vuelo agregado.");
}

void ActualizarVuelo()
{
    repositorio.Listar();
    int id = Entrada.Entero("ID del vuelo a actualizar: ");
    if (!repositorio.Existe(id))
    {
        Console.WriteLine("No existe un vuelo con ese ID.");
        return;
    }

    decimal precio = Entrada.Decimal("Nuevo precio: ");
    string estado = Entrada.Estado();
    repositorio.Actualizar(id, precio, estado);
    Console.WriteLine("Vuelo actualizado.");
}

void EliminarVuelo()
{
    repositorio.Listar();
    int id = Entrada.Entero("ID del vuelo a eliminar: ");
    if (!repositorio.Existe(id))
    {
        Console.WriteLine("No existe un vuelo con ese ID.");
        return;
    }

    if (!Entrada.Confirmar("Seguro que desea eliminarlo?"))
    {
        Console.WriteLine("Eliminacion cancelada.");
        return;
    }

    repositorio.Eliminar(id);
    Console.WriteLine("Vuelo eliminado.");
}

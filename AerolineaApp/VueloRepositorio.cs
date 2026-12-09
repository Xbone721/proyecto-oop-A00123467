using Npgsql;

namespace AerolineaApp;

// Todas las operaciones con la base de datos
public class VueloRepositorio
{
    private readonly string _cadenaConexion;

    public VueloRepositorio(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private NpgsqlConnection Abrir()
    {
        var conexion = new NpgsqlConnection(_cadenaConexion);
        conexion.Open();
        return conexion;
    }

    // Ejecuta un SELECT y muestra los resultados como tabla
    private void Mostrar(string sql, params NpgsqlParameter[] parametros)
    {
        using var conexion = Abrir();
        using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        using var lector = comando.ExecuteReader();

        if (!lector.HasRows)
        {
            Console.WriteLine("No se encontraron registros.");
            return;
        }

        // Encabezados
        for (int i = 0; i < lector.FieldCount; i++)
            Console.Write($"{lector.GetName(i),-18}");
        Console.WriteLine();
        Console.WriteLine(new string('-', lector.FieldCount * 18));

        // Filas
        while (lector.Read())
        {
            for (int i = 0; i < lector.FieldCount; i++)
            {
                object valor = lector.GetValue(i);
                string texto = valor is DateTime f ? f.ToString("yyyy-MM-dd")
                             : valor is DateOnly d ? d.ToString("yyyy-MM-dd")
                             : valor.ToString() ?? "";
                Console.Write($"{texto,-18}");
            }
            Console.WriteLine();
        }
    }

    // Ejecuta INSERT, UPDATE o DELETE y devuelve las filas afectadas
    private int Ejecutar(string sql, params NpgsqlParameter[] parametros)
    {
        using var conexion = Abrir();
        using var comando = new NpgsqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        return comando.ExecuteNonQuery();
    }

    // 1. Listar la tabla principal
    public void Listar()
    {
        Mostrar(@"SELECT id_vuelo AS id, codigo, origen, destino, fecha, precio, estado
                  FROM vuelos
                  ORDER BY id_vuelo");
    }

    // 2. Buscar por destino (ILIKE ignora mayusculas)
    public void BuscarPorDestino(string destino)
    {
        Mostrar(@"SELECT id_vuelo AS id, codigo, origen, destino, fecha, precio, estado
                  FROM vuelos
                  WHERE destino ILIKE @destino
                  ORDER BY fecha",
            new NpgsqlParameter("destino", "%" + destino + "%"));
    }

    // 3. Consulta con JOIN
    public void ListarReservas()
    {
        Mostrar(@"SELECT p.nombre AS pasajero, v.codigo AS vuelo, v.destino,
                         a.modelo AS avion, r.asiento, r.clase
                  FROM reservas r
                  INNER JOIN pasajeros p ON r.id_pasajero = p.id_pasajero
                  INNER JOIN vuelos v ON r.id_vuelo = v.id_vuelo
                  INNER JOIN aviones a ON v.id_avion = a.id_avion
                  ORDER BY v.codigo, r.asiento");
    }

    // 4. Estadistica: reservas e ingresos por destino
    public void Estadisticas()
    {
        Mostrar(@"SELECT v.destino, COUNT(r.id_reserva) AS reservas,
                         SUM(v.precio) AS ingresos
                  FROM vuelos v
                  INNER JOIN reservas r ON v.id_vuelo = r.id_vuelo
                  WHERE v.estado <> 'Cancelado'
                  GROUP BY v.destino
                  ORDER BY ingresos DESC");
    }

    // Lista los aviones para elegir uno al agregar un vuelo
    public void ListarAviones()
    {
        Mostrar("SELECT id_avion AS id, matricula, modelo, capacidad FROM aviones ORDER BY id_avion");
    }

    // 5. INSERT
    public int Agregar(string codigo, string origen, string destino,
                       DateOnly fecha, decimal precio, int idAvion)
    {
        return Ejecutar(@"INSERT INTO vuelos (codigo, origen, destino, fecha, precio, id_avion)
                          VALUES (@codigo, @origen, @destino, @fecha, @precio, @idAvion)",
            new NpgsqlParameter("codigo", codigo),
            new NpgsqlParameter("origen", origen),
            new NpgsqlParameter("destino", destino),
            new NpgsqlParameter("fecha", fecha),
            new NpgsqlParameter("precio", precio),
            new NpgsqlParameter("idAvion", idAvion));
    }

    // 6. UPDATE
    public int Actualizar(int id, decimal precio, string estado)
    {
        return Ejecutar("UPDATE vuelos SET precio = @precio, estado = @estado WHERE id_vuelo = @id",
            new NpgsqlParameter("precio", precio),
            new NpgsqlParameter("estado", estado),
            new NpgsqlParameter("id", id));
    }

    // Verifica que el vuelo exista antes de actualizar o eliminar
    public bool Existe(int id)
    {
        using var conexion = Abrir();
        using var comando = new NpgsqlCommand("SELECT COUNT(*) FROM vuelos WHERE id_vuelo = @id", conexion);
        comando.Parameters.AddWithValue("id", id);
        return Convert.ToInt64(comando.ExecuteScalar()) > 0;
    }

    // 7. DELETE
    public int Eliminar(int id)
    {
        return Ejecutar("DELETE FROM vuelos WHERE id_vuelo = @id",
            new NpgsqlParameter("id", id));
    }
}

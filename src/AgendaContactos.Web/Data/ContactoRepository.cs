using AgendaContactos.Web.Models;
using Microsoft.Data.Sqlite;

namespace AgendaContactos.Web.Data;

public sealed class CorreoDuplicadoException : Exception
{
    public CorreoDuplicadoException(string correo, Exception? innerException = null)
        : base($"Ya existe un contacto registrado con el correo '{correo}'.", innerException)
    {
    }
}

public sealed class ContactoRepository
{
    private readonly string _connectionString;

    public ContactoRepository(string dbPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dbPath);

        var fullPath = Path.GetFullPath(dbPath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = fullPath
        }.ToString();
    }

    public void Initialize(bool seedSampleData = true)
    {
        using var connection = OpenConnection();

        bool tableExisted;
        using (var checkCmd = connection.CreateCommand())
        {
            checkCmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Contactos';";
            var count = Convert.ToInt64(checkCmd.ExecuteScalar());
            tableExisted = count > 0;
        }

        using (var createCmd = connection.CreateCommand())
        {
            createCmd.CommandText = """
                CREATE TABLE IF NOT EXISTS Contactos (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL,
                    Telefono TEXT NOT NULL,
                    Correo TEXT NOT NULL UNIQUE COLLATE NOCASE,
                    Direccion TEXT NOT NULL DEFAULT '',
                    Empresa TEXT NOT NULL DEFAULT '',
                    FechaCreacion TEXT NOT NULL,
                    FechaActualizacion TEXT NOT NULL
                );
                """;
            createCmd.ExecuteNonQuery();
        }

        if (!tableExisted && seedSampleData)
        {
            var seedContactos = new[]
            {
                new ContactoRequest
                {
                    Nombre = "María Fernanda Pérez",
                    Telefono = "809-555-0142",
                    Correo = "maria.perez@techsoluciones.do",
                    Direccion = "Av. Abraham Lincoln #45, Santo Domingo",
                    Empresa = "TechSoluciones RD"
                },
                new ContactoRequest
                {
                    Nombre = "Carlos Eduardo Gómez",
                    Telefono = "829-555-0188",
                    Correo = "carlos.gomez@grupocaribe.com",
                    Direccion = "Calle El Sol #78, Santiago de los Caballeros",
                    Empresa = "Grupo Caribeño"
                },
                new ContactoRequest
                {
                    Nombre = "Ana Sofía Rodríguez",
                    Telefono = "849-555-0124",
                    Correo = "ana.rodriguez@innovadigital.do",
                    Direccion = "Av. Winston Churchill #112, Piantini",
                    Empresa = "Innova Digital"
                }
            };

            foreach (var contacto in seedContactos)
            {
                Insertar(contacto);
            }
        }
    }

    public List<Contacto> ConsultarTodos(string? busqueda = null)
    {
        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();

        if (string.IsNullOrWhiteSpace(busqueda))
        {
            cmd.CommandText = """
                SELECT Id, Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion
                FROM Contactos
                ORDER BY Id DESC;
                """;
        }
        else
        {
            cmd.CommandText = """
                SELECT Id, Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion
                FROM Contactos
                WHERE CAST(Id AS TEXT) LIKE @q
                   OR Nombre LIKE @q
                   OR Telefono LIKE @q
                   OR Correo LIKE @q
                   OR Direccion LIKE @q
                   OR Empresa LIKE @q
                ORDER BY Id DESC;
                """;
            cmd.Parameters.AddWithValue("@q", $"%{busqueda.Trim()}%");
        }

        var lista = new List<Contacto>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(MapContacto(reader));
        }

        return lista;
    }

    public Contacto? ConsultarPorId(int id)
    {
        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion
            FROM Contactos
            WHERE Id = @id;
            """;
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapContacto(reader) : null;
    }

    public Contacto Insertar(ContactoRequest request)
    {
        var limpio = request.Normalizar();
        var ahora = DateTime.UtcNow.ToString("O");

        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Contactos (Nombre, Telefono, Correo, Direccion, Empresa, FechaCreacion, FechaActualizacion)
            VALUES (@nombre, @telefono, @correo, @direccion, @empresa, @creacion, @actualizacion);
            SELECT last_insert_rowid();
            """;
        BindContactParameters(cmd, limpio);
        cmd.Parameters.AddWithValue("@creacion", ahora);
        cmd.Parameters.AddWithValue("@actualizacion", ahora);

        try
        {
            var newId = Convert.ToInt32(cmd.ExecuteScalar());
            return ConsultarPorId(newId)
                ?? throw new InvalidOperationException("No se pudo recuperar el contacto recién insertado.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new CorreoDuplicadoException(limpio.Correo ?? string.Empty, ex);
        }
    }

    public Contacto? Actualizar(int id, ContactoRequest request)
    {
        var limpio = request.Normalizar();
        var ahora = DateTime.UtcNow.ToString("O");

        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            UPDATE Contactos
            SET Nombre = @nombre,
                Telefono = @telefono,
                Correo = @correo,
                Direccion = @direccion,
                Empresa = @empresa,
                FechaActualizacion = @actualizacion
            WHERE Id = @id;
            """;
        cmd.Parameters.AddWithValue("@id", id);
        BindContactParameters(cmd, limpio);
        cmd.Parameters.AddWithValue("@actualizacion", ahora);

        try
        {
            var filasAfectadas = cmd.ExecuteNonQuery();
            return filasAfectadas == 0 ? null : ConsultarPorId(id);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            throw new CorreoDuplicadoException(limpio.Correo ?? string.Empty, ex);
        }
    }

    public bool Eliminar(int id)
    {
        using var connection = OpenConnection();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "DELETE FROM Contactos WHERE Id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery() > 0;
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static void BindContactParameters(SqliteCommand cmd, ContactoRequest limpio)
    {
        cmd.Parameters.AddWithValue("@nombre", limpio.Nombre ?? string.Empty);
        cmd.Parameters.AddWithValue("@telefono", limpio.Telefono ?? string.Empty);
        cmd.Parameters.AddWithValue("@correo", limpio.Correo ?? string.Empty);
        cmd.Parameters.AddWithValue("@direccion", limpio.Direccion ?? string.Empty);
        cmd.Parameters.AddWithValue("@empresa", limpio.Empresa ?? string.Empty);
    }

    private static Contacto MapContacto(SqliteDataReader reader) => new(
        Id: reader.GetInt32(0),
        Nombre: reader.GetString(1),
        Telefono: reader.GetString(2),
        Correo: reader.GetString(3),
        Direccion: reader.GetString(4),
        Empresa: reader.GetString(5),
        FechaCreacion: reader.GetString(6),
        FechaActualizacion: reader.GetString(7)
    );
}

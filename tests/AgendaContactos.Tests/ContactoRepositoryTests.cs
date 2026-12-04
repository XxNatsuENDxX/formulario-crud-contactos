using AgendaContactos.Web.Data;
using AgendaContactos.Web.Models;
using Microsoft.Data.Sqlite;

namespace AgendaContactos.Tests;

public sealed class ContactoRepositoryTests : IDisposable
{
    private readonly string _dbPath;

    public ContactoRepositoryTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"agenda_test_{Guid.NewGuid():N}.db");
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            File.Delete(_dbPath);
        }
    }

    private ContactoRepository CrearRepositorioInicializado(bool seedSampleData = false)
    {
        var repo = new ContactoRepository(_dbPath);
        repo.Initialize(seedSampleData);
        return repo;
    }

    [Fact]
    public void Insertar_Y_ConsultarPorId_GuardaYRecuperaContacto()
    {
        var repo = CrearRepositorioInicializado();
        var solicitud = new ContactoRequest
        {
            Nombre = "  Laura Jiménez  ",
            Telefono = "809-555-0190",
            Correo = "laura.jimenez@ejemplo.com",
            Direccion = "Calle Las Damas #10",
            Empresa = "Servicios Caribe"
        };

        var creado = repo.Insertar(solicitud);
        var recuperado = repo.ConsultarPorId(creado.Id);

        Assert.NotNull(recuperado);
        Assert.True(creado.Id > 0);
        Assert.Equal("Laura Jiménez", recuperado.Nombre);
        Assert.Equal("809-555-0190", recuperado.Telefono);
        Assert.Equal("laura.jimenez@ejemplo.com", recuperado.Correo);
        Assert.Equal("Calle Las Damas #10", recuperado.Direccion);
        Assert.Equal("Servicios Caribe", recuperado.Empresa);
        Assert.False(string.IsNullOrWhiteSpace(recuperado.FechaCreacion));
        Assert.False(string.IsNullOrWhiteSpace(recuperado.FechaActualizacion));
    }

    [Fact]
    public void ConsultarTodos_ConFiltroBusqueda_FiltraCorrectamente()
    {
        var repo = CrearRepositorioInicializado();
        repo.Insertar(new ContactoRequest
        {
            Nombre = "Pedro Martínez",
            Telefono = "809-555-1111",
            Correo = "pedro@alfa.do",
            Empresa = "Alfa Constructora",
            Direccion = "Santo Domingo"
        });
        repo.Insertar(new ContactoRequest
        {
            Nombre = "Sofía Castillo",
            Telefono = "829-555-2222",
            Correo = "sofia@beta.do",
            Empresa = "Beta Finanzas",
            Direccion = "Santiago"
        });

        var todos = repo.ConsultarTodos();
        var porEmpresa = repo.ConsultarTodos("Beta");
        var porTelefono = repo.ConsultarTodos("1111");
        var sinCoincidencias = repo.ConsultarTodos("InexistenteXYZ");

        Assert.Equal(2, todos.Count);
        Assert.Single(porEmpresa);
        Assert.Equal("Sofía Castillo", porEmpresa[0].Nombre);
        Assert.Single(porTelefono);
        Assert.Equal("Pedro Martínez", porTelefono[0].Nombre);
        Assert.Empty(sinCoincidencias);
    }

    [Fact]
    public void Actualizar_ContactoExistente_ModificaCamposYFecha()
    {
        var repo = CrearRepositorioInicializado();
        var original = repo.Insertar(new ContactoRequest
        {
            Nombre = "Luis Ramírez",
            Telefono = "809-555-3333",
            Correo = "luis@ejemplo.do",
            Empresa = "Empresa Inicial",
            Direccion = "Dirección Inicial"
        });

        Thread.Sleep(15);

        var actualizado = repo.Actualizar(original.Id, new ContactoRequest
        {
            Nombre = "Luis Miguel Ramírez",
            Telefono = "849-555-4444",
            Correo = "luis.miguel@ejemplo.do",
            Empresa = "Empresa Actualizada",
            Direccion = "Nueva Dirección #99"
        });

        Assert.NotNull(actualizado);
        Assert.Equal(original.Id, actualizado.Id);
        Assert.Equal("Luis Miguel Ramírez", actualizado.Nombre);
        Assert.Equal("849-555-4444", actualizado.Telefono);
        Assert.Equal("luis.miguel@ejemplo.do", actualizado.Correo);
        Assert.Equal("Empresa Actualizada", actualizado.Empresa);
        Assert.Equal("Nueva Dirección #99", actualizado.Direccion);
        Assert.Equal(original.FechaCreacion, actualizado.FechaCreacion);
        Assert.NotEqual(original.FechaActualizacion, actualizado.FechaActualizacion);
    }

    [Fact]
    public void Eliminar_ContactoExistente_BorraRegistroYRetornaTrue()
    {
        var repo = CrearRepositorioInicializado();
        var creado = repo.Insertar(new ContactoRequest
        {
            Nombre = "Contacto Temporal",
            Telefono = "809-555-9999",
            Correo = "temporal@ejemplo.do"
        });

        var eliminado = repo.Eliminar(creado.Id);
        var segundoIntento = repo.Eliminar(creado.Id);
        var consulta = repo.ConsultarPorId(creado.Id);

        Assert.True(eliminado);
        Assert.False(segundoIntento);
        Assert.Null(consulta);
    }

    [Fact]
    public void Insertar_CorreoDuplicadoCaseInsensitive_LanzaExcepcion()
    {
        var repo = CrearRepositorioInicializado();
        repo.Insertar(new ContactoRequest
        {
            Nombre = "Ana Morales",
            Telefono = "809-555-1000",
            Correo = "Ana.Morales@Ejemplo.com"
        });

        Assert.Throws<CorreoDuplicadoException>(() => repo.Insertar(new ContactoRequest
        {
            Nombre = "Otra Persona",
            Telefono = "809-555-2000",
            Correo = "ana.morales@ejemplo.com"
        }));
    }

    [Fact]
    public void Initialize_ConSeed_SoloInsertaUnaVezYNoResucitaBorrados()
    {
        var repo = CrearRepositorioInicializado(seedSampleData: true);
        var iniciales = repo.ConsultarTodos();
        Assert.Equal(3, iniciales.Count);

        foreach (var contacto in iniciales)
        {
            Assert.True(repo.Eliminar(contacto.Id));
        }
        Assert.Empty(repo.ConsultarTodos());

        repo.Initialize(seedSampleData: true);
        Assert.Empty(repo.ConsultarTodos());
    }

    [Fact]
    public void ContactoRequest_Validate_RechazaCamposInvalidos()
    {
        var invalida = new ContactoRequest
        {
            Nombre = "A",
            Telefono = "abc",
            Correo = "correo-invalido",
            Direccion = new string('x', 201),
            Empresa = new string('y', 121)
        };

        var errores = invalida.Validate();

        Assert.True(errores.ContainsKey("nombre"));
        Assert.True(errores.ContainsKey("telefono"));
        Assert.True(errores.ContainsKey("correo"));
        Assert.True(errores.ContainsKey("direccion"));
        Assert.True(errores.ContainsKey("empresa"));

        var valida = new ContactoRequest
        {
            Nombre = "Carmen Díaz",
            Telefono = "+1 (809) 555-0155",
            Correo = "carmen.diaz@empresa.com",
            Direccion = "Av. 27 de Febrero",
            Empresa = "Díaz & Asociados"
        };

        Assert.Empty(valida.Validate());
    }
}

using AgendaContactos.Web.Data;
using AgendaContactos.Web.Models;

var builder = WebApplication.CreateBuilder(args);

var dbPath = builder.Configuration["DatabasePath"]
    ?? Path.Combine(builder.Environment.ContentRootPath, "data", "agenda.db");

builder.Services.AddSingleton(_ =>
{
    var repository = new ContactoRepository(dbPath);
    repository.Initialize(seedSampleData: true);
    return repository;
});

var app = builder.Build();

app.Services.GetRequiredService<ContactoRepository>();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", (ContactoRepository repo) =>
{
    var total = repo.ConsultarTodos().Count;
    return Results.Ok(new
    {
        status = "ok",
        motor = "SQLite",
        registros = total
    });
});

app.MapGet("/api/contactos", (string? q, ContactoRepository repo) =>
{
    var contactos = repo.ConsultarTodos(q);
    return Results.Ok(contactos);
});

app.MapGet("/api/contactos/{id:int}", (int id, ContactoRepository repo) =>
{
    var contacto = repo.ConsultarPorId(id);
    return contacto is null
        ? Results.NotFound(new { error = "Contacto no encontrado." })
        : Results.Ok(contacto);
});

app.MapPost("/api/contactos", (ContactoRequest? request, ContactoRepository repo) =>
{
    if (request is null)
    {
        return Results.BadRequest(new { error = "El cuerpo de la solicitud es obligatorio." });
    }

    var errores = request.Validate();
    if (errores.Count > 0)
    {
        return Results.BadRequest(new
        {
            error = "Por favor corrige los errores de validación.",
            detalles = errores
        });
    }

    try
    {
        var creado = repo.Insertar(request);
        return Results.Created($"/api/contactos/{creado.Id}", creado);
    }
    catch (CorreoDuplicadoException)
    {
        return Results.Conflict(new
        {
            error = "Ya existe un contacto registrado con ese correo electrónico."
        });
    }
});

app.MapPut("/api/contactos/{id:int}", (int id, ContactoRequest? request, ContactoRepository repo) =>
{
    if (request is null)
    {
        return Results.BadRequest(new { error = "El cuerpo de la solicitud es obligatorio." });
    }

    var errores = request.Validate();
    if (errores.Count > 0)
    {
        return Results.BadRequest(new
        {
            error = "Por favor corrige los errores de validación.",
            detalles = errores
        });
    }

    try
    {
        var actualizado = repo.Actualizar(id, request);
        return actualizado is null
            ? Results.NotFound(new { error = "Contacto no encontrado." })
            : Results.Ok(actualizado);
    }
    catch (CorreoDuplicadoException)
    {
        return Results.Conflict(new
        {
            error = "Ya existe un contacto registrado con ese correo electrónico."
        });
    }
});

app.MapDelete("/api/contactos/{id:int}", (int id, ContactoRepository repo) =>
{
    var eliminado = repo.Eliminar(id);
    return eliminado
        ? Results.Ok(new { mensaje = "Contacto eliminado correctamente.", id })
        : Results.NotFound(new { error = "Contacto no encontrado." });
});

app.Lifetime.ApplicationStarted.Register(() =>
{
    var urls = app.Urls.Count > 0 ? string.Join(", ", app.Urls) : "http://localhost:5050";
    Console.WriteLine();
    Console.WriteLine("=================================================================");
    Console.WriteLine("  Agenda de Contactos y Clientes - Formulario CRUD (SQLite)");
    Console.WriteLine($"  Disponible en: {urls}");
    Console.WriteLine($"  Base de datos: {Path.GetFullPath(dbPath)}");
    Console.WriteLine("=================================================================");
    Console.WriteLine();
});

app.Run();

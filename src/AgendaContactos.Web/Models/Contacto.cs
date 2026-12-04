using System.Net.Mail;
using System.Text.RegularExpressions;

namespace AgendaContactos.Web.Models;

public sealed record Contacto(
    int Id,
    string Nombre,
    string Telefono,
    string Correo,
    string Direccion,
    string Empresa,
    string FechaCreacion,
    string FechaActualizacion
);

public sealed partial class ContactoRequest
{
    public string? Nombre { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
    public string? Empresa { get; set; }

    [GeneratedRegex(@"^[0-9+\-()\s]{7,30}$")]
    private static partial Regex TelefonoRegex();

    public ContactoRequest Normalizar() => new()
    {
        Nombre = (Nombre ?? string.Empty).Trim(),
        Telefono = (Telefono ?? string.Empty).Trim(),
        Correo = (Correo ?? string.Empty).Trim(),
        Direccion = (Direccion ?? string.Empty).Trim(),
        Empresa = (Empresa ?? string.Empty).Trim()
    };

    public Dictionary<string, string> Validate()
    {
        var errores = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var nombre = (Nombre ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(nombre))
        {
            errores["nombre"] = "El nombre completo es obligatorio.";
        }
        else if (nombre.Length is < 2 or > 120)
        {
            errores["nombre"] = "El nombre debe tener entre 2 y 120 caracteres.";
        }

        var telefono = (Telefono ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(telefono))
        {
            errores["telefono"] = "El teléfono es obligatorio.";
        }
        else if (telefono.Length is < 7 or > 30 || !TelefonoRegex().IsMatch(telefono))
        {
            errores["telefono"] = "Ingresa un teléfono válido (7 a 30 caracteres: dígitos, espacios, +, -, paréntesis).";
        }

        var correo = (Correo ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(correo))
        {
            errores["correo"] = "El correo electrónico es obligatorio.";
        }
        else if (correo.Length > 150 || !EsCorreoValido(correo))
        {
            errores["correo"] = "Ingresa un correo electrónico válido (máximo 150 caracteres).";
        }

        var direccion = (Direccion ?? string.Empty).Trim();
        if (direccion.Length > 200)
        {
            errores["direccion"] = "La dirección no puede exceder los 200 caracteres.";
        }

        var empresa = (Empresa ?? string.Empty).Trim();
        if (empresa.Length > 120)
        {
            errores["empresa"] = "La empresa no puede exceder los 120 caracteres.";
        }

        return errores;
    }

    private static bool EsCorreoValido(string correo)
    {
        try
        {
            var addr = new MailAddress(correo);
            if (!string.Equals(addr.Address, correo, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var atIndex = correo.IndexOf('@');
            if (atIndex <= 0 || atIndex == correo.Length - 1)
            {
                return false;
            }

            var domain = correo[(atIndex + 1)..];
            return domain.Contains('.') && !domain.StartsWith('.') && !domain.EndsWith('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}

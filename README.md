# Agenda de Contactos y Clientes — Formulario Web CRUD

Aplicación web full-stack en español para gestionar una **Agenda de Contactos y Clientes** con operaciones completas **CRUD** (**Insertar**, **Consultar**, **Modificar** y **Borrar**) conectadas a una base de datos relacional **SQLite**.

## Cumplimiento de Requisitos

- [x] **1. Insertar nuevos registros:** Formulario web con validación en cliente y servidor (`POST /api/contactos`).
- [x] **2. Modificar registros existentes:** Modo de edición integrado en el formulario (`PUT /api/contactos/{id}`).
- [x] **3. Borrar registros:** Eliminación segura con modal de confirmación (`DELETE /api/contactos/{id}`).
- [x] **4. Consultar registros guardados:** Tabla interactiva con búsqueda en tiempo real por ID, nombre, teléfono, correo, empresa o dirección, además de vista de detalle (`GET /api/contactos` y `GET /api/contactos/{id}`).
- [x] **5. Lenguaje de programación:** C# (.NET 10 / ASP.NET Core Minimal API) + HTML5, CSS3 y JavaScript moderno.
- [x] **6. Manejador de base de datos:** SQLite (`Microsoft.Data.Sqlite`) con consultas SQL parametrizadas.
- [x] **7. Uso de Inteligencia Artificial:** Se utilizaron herramientas de IA como apoyo puntual durante el desarrollo.
- [x] **8 y 9. Código en GitHub:** Todo el código fuente y documentación publicados en este repositorio público.

## Stack Tecnológico

- **Backend:** C#, ASP.NET Core Minimal API (`net10.0`)
- **Base de datos:** SQLite (`Microsoft.Data.Sqlite` 11.0.0)
- **Frontend:** HTML5 semántico, CSS3 moderno responsivo y JavaScript (`fetch` API, sin dependencias externas)
- **Pruebas:** xUnit (`AgendaContactos.Tests`)

## Estructura del Proyecto

```text
formulario-crud-contactos/
├── .gitignore
├── README.md
├── FormularioCrud.slnx
├── database/
│   └── schema.sql
├── src/
│   └── AgendaContactos.Web/
│       ├── AgendaContactos.Web.csproj
│       ├── Program.cs
│       ├── Models/
│       │   └── Contacto.cs
│       ├── Data/
│       │   └── ContactoRepository.cs
│       ├── Properties/
│       │   └── launchSettings.json
│       └── wwwroot/
│           ├── index.html
│           ├── styles.css
│           └── app.js
└── tests/
    └── AgendaContactos.Tests/
        ├── AgendaContactos.Tests.csproj
        └── ContactoRepositoryTests.cs
```

## Esquema de Base de Datos (`Contactos`)

Definido en [database/schema.sql](database/schema.sql) y creado automáticamente al iniciar la aplicación en `src/AgendaContactos.Web/data/agenda.db`:

| Columna | Tipo SQLite | Restricciones | Descripción |
| :--- | :--- | :--- | :--- |
| `Id` | `INTEGER` | `PRIMARY KEY AUTOINCREMENT` | Identificador único del contacto |
| `Nombre` | `TEXT` | `NOT NULL` | Nombre completo (2–120 caracteres) |
| `Telefono` | `TEXT` | `NOT NULL` | Teléfono de contacto (7–30 caracteres) |
| `Correo` | `TEXT` | `NOT NULL UNIQUE COLLATE NOCASE` | Correo electrónico único |
| `Direccion` | `TEXT` | `NOT NULL DEFAULT ''` | Dirección física (opcional) |
| `Empresa` | `TEXT` | `NOT NULL DEFAULT ''` | Empresa u organización (opcional) |
| `FechaCreacion` | `TEXT` | `NOT NULL` | Marca de tiempo UTC ISO 8601 |
| `FechaActualizacion` | `TEXT` | `NOT NULL` | Última modificación UTC ISO 8601 |

## Endpoints de la API REST

| Método | Ruta | Operación |
| :--- | :--- | :--- |
| `GET` | `/api/health` | Verifica estado de la aplicación y cantidad de registros en SQLite |
| `GET` | `/api/contactos?q=...` | Consulta todos los contactos o filtra por término de búsqueda |
| `GET` | `/api/contactos/{id}` | Consulta un contacto específico por su `Id` |
| `POST` | `/api/contactos` | Inserta un nuevo contacto |
| `PUT` | `/api/contactos/{id}` | Modifica los datos de un contacto existente |
| `DELETE` | `/api/contactos/{id}` | Borra un contacto por su `Id` |

## Cómo Ejecutar el Proyecto Localmente

### Prerrequisitos
- [.NET SDK 10.0](https://dotnet.microsoft.com/download) o superior.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone https://github.com/XxNatsuENDxX/formulario-crud-contactos.git
   cd formulario-crud-contactos
   ```
2. Ejecutar la aplicación web:
   ```bash
   dotnet run --project src/AgendaContactos.Web
   ```
3. Abrir en el navegador:
   ```text
   http://localhost:5050
   ```
4. Ejecutar las pruebas unitarias:
   ```bash
   dotnet test
   ```

## Uso de Inteligencia Artificial

Se utilizaron herramientas de inteligencia artificial como apoyo puntual durante el desarrollo del proyecto para consultas técnicas, revisión de código y documentación.

## Datos Académicos

- **Estudiante:** César Adrián Aybar Montes De Oca
- **Matrícula:** 100692670
- **Institución:** Escuela de Informática, Facultad de Ciencias, Universidad Autónoma de Santo Domingo (UASD)
- **Asignatura:** INF5170-01: Laboratorio de Lenguaje de Programación III
- **Docente:** Radhamés Silverio González, Mtra. Marlenis Concepción
- **Fecha:** Diciembre, 2026
- **GitHub:** [@XxNatsuENDxX](https://github.com/XxNatsuENDxX)

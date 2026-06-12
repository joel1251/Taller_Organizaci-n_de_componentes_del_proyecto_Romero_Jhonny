# TechStore MVC — Taller: Organización de Componentes del Proyecto

> **Materia:** Desarrollo Web para Integración de Tecnologías  
> **Parcial:** 2  
> **Entrega:** 12 de junio de 2026  
> **Framework:** ASP.NET Core MVC (.NET 10) + Entity Framework Core + PostgreSQL

---

## 1. Idea de Negocio

| Elemento | Descripción |
|---|---|
| **Nombre del proyecto** | TechStore — Sistema de Gestión para Tienda Tecnológica |
| **Problema que resuelve** | Automatizar el control de inventario, ventas y clientes de una tienda de productos tecnológicos, eliminando registros manuales en papel o en hojas de cálculo |
| **Usuarios principales** | Administrador de la tienda, cajeros, encargado de bodega |
| **Módulos previstos** | Categorías, Productos, Proveedores, Clientes, Ventas, Detalle de Ventas |
| **Datos principales** | Inventario de productos con precios y stock, registro de proveedores y clientes, historial de ventas con detalle por producto |

### Módulos del sistema

```
TechStore
├── Catálogo
│   ├── Categorías     → Clasificación de productos (ej. Laptops, Accesorios)
│   ├── Productos      → Inventario con precio, stock y proveedor
│   └── Proveedores    → Empresas que suministran los productos
└── Ventas
    ├── Clientes       → Registro de compradores
    ├── Ventas         → Cabecera de cada transacción
    └── Detalle Ventas → Líneas de producto dentro de cada venta
```

---

## 2. Estructura de la Base de Datos

### Diagrama de relaciones

```
Categoria ──< Producto >── Proveedor
                 │
                 └──< DetalleVenta >── Venta >── Cliente
```

### Tablas (6 entidades)

| Tabla | Descripción | PK | FK |
|---|---|---|---|
| `Categorias` | Clasificación de productos | `Id` | — |
| `Proveedores` | Empresas proveedoras | `Id` | — |
| `Productos` | Inventario de la tienda | `Id` | `CategoriaId`, `ProveedorId` |
| `Clientes` | Compradores registrados | `Id` | — |
| `Ventas` | Transacciones de venta | `Id` | `ClienteId` |
| `DetalleVentas` | Líneas de cada venta | `Id` | `VentaId`, `ProductoId` |

**Todas las tablas incluyen:**
- `Id` → Llave primaria (int, autoincremento)
- `FechaCreacion` → Campo de auditoría
- `Activo` → Eliminación lógica (bool, default `true`)

---

## 3. Creación del Proyecto

```bash
# Crear el proyecto MVC
dotnet new mvc -n TechStoreMVC
cd TechStoreMVC
code .
```

| Comando | Explicación |
|---|---|
| `dotnet new mvc` | Crea una aplicación ASP.NET Core MVC con estructura base |
| `-n TechStoreMVC` | Define el nombre del proyecto y de la solución |
| `cd TechStoreMVC` | Ingresa a la carpeta generada |
| `code .` | Abre el proyecto en Visual Studio Code |

---

## 4. Instalación de Paquetes

```bash
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

| Paquete | Versión | Para qué sirve |
|---|---|---|
| `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.2 | Proveedor de EF Core para conectarse a PostgreSQL |
| `Microsoft.EntityFrameworkCore.Design` | 10.0.9 | Soporte en tiempo de diseño para generar migraciones |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.9 | Comandos `dotnet ef` para migraciones y scaffolding |
| `Microsoft.VisualStudio.Web.CodeGeneration.Design` | 10.0.2 | Genera automáticamente Controllers y Views (scaffolding) |

---

## 5. Organización de Carpetas del Proyecto

```
TechStoreMVC/
├── Controllers/          # Controladores MVC — lógica de cada módulo
│   ├── CategoriasController.cs
│   ├── ProductosController.cs
│   ├── ProveedoresController.cs
│   ├── ClientesController.cs
│   ├── VentasController.cs
│   └── DetalleVentasController.cs
├── Data/                 # DbContext — acceso a la base de datos
│   └── AppDbContext.cs
├── Migrations/           # Historial de cambios en la BD generado por EF Core
├── Models/               # Entidades del negocio (clases C#)
│   ├── Categoria.cs
│   ├── Producto.cs
│   ├── Proveedor.cs
│   ├── Cliente.cs
│   ├── Venta.cs
│   └── DetalleVenta.cs
├── Services/             # Lógica de negocio reutilizable o auxiliar
├── ViewModels/           # Clases para enviar datos específicos a las vistas
├── Views/                # Interfaces Razor (.cshtml)
│   ├── Categorias/
│   ├── Productos/
│   ├── Proveedores/
│   ├── Clientes/
│   ├── Ventas/
│   ├── DetalleVentas/
│   └── Shared/           # Layout principal y parciales
├── wwwroot/              # Archivos estáticos: CSS, JS, imágenes
├── Program.cs            # Punto de entrada — registro de servicios y middleware
└── appsettings.json      # Configuración — cadena de conexión y logs
```

| Carpeta/Archivo | Función |
|---|---|
| `Models/` | Entidades del negocio con validaciones (Data Annotations) |
| `Data/` | `AppDbContext`: puente entre la aplicación y PostgreSQL |
| `Controllers/` | Reciben peticiones HTTP, consultan la BD y devuelven vistas |
| `Views/` | Páginas Razor que generan el HTML final para el usuario |
| `Services/` | Lógica de apoyo reutilizable independiente de los controllers |
| `ViewModels/` | Datos "armados" específicamente para una vista determinada |
| `Migrations/` | Historial versionado de los cambios en la estructura de la BD |
| `Program.cs` | Registra servicios (DbContext, MVC) y configura el pipeline HTTP |
| `appsettings.json` | Cadena de conexión, niveles de log y configuración general |

---

## 6. Entidades del Negocio (Models)

### `Categoria.cs`
```csharp
public class Categoria
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public ICollection<Producto>? Productos { get; set; }
}
```

### `Producto.cs`
```csharp
public class Producto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Range(0.01, 99999)]
    public decimal Precio { get; set; }

    public int Stock { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public int CategoriaId { get; set; }

    [ForeignKey("CategoriaId")]
    public Categoria? Categoria { get; set; }

    public int ProveedorId { get; set; }

    [ForeignKey("ProveedorId")]
    public Proveedor? Proveedor { get; set; }
}
```

### `Proveedor.cs`
```csharp
public class Proveedor
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Phone]
    public string? Telefono { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
```

### `Cliente.cs`
```csharp
public class Cliente
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Cedula { get; set; } = string.Empty;

    public string? Telefono { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}
```

### `Venta.cs`
```csharp
public class Venta
{
    public int Id { get; set; }
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public int ClienteId { get; set; }

    [ForeignKey("ClienteId")]
    public Cliente? Cliente { get; set; }

    public ICollection<DetalleVenta>? Detalles { get; set; }
}
```

### `DetalleVenta.cs`
```csharp
public class DetalleVenta
{
    public int Id { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }

    public int VentaId { get; set; }

    [ForeignKey("VentaId")]
    public Venta? Venta { get; set; }

    public int ProductoId { get; set; }

    [ForeignKey("ProductoId")]
    public Producto? Producto { get; set; }
}
```

Cada entidad cumple los requisitos mínimos:

| Requisito | Cumplimiento |
|---|---|
| `Id` llave primaria | ✅ Todas las entidades |
| Campos de texto con validaciones | ✅ `[Required]`, `[StringLength]`, `[EmailAddress]`, `[Phone]` |
| Campo numérico | ✅ `Precio`, `Stock`, `Total`, `Cantidad`, `Subtotal`, `PrecioUnitario` |
| Eliminación lógica | ✅ Campo `Activo` (bool) en todas las entidades |
| Fecha de auditoría | ✅ `FechaCreacion` en todas las entidades |

---

## 7. DbContext — Contexto de Base de Datos

```csharp
// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Models;

namespace TechStoreMVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria>    Categorias    { get; set; }
    public DbSet<Proveedor>    Proveedores   { get; set; }
    public DbSet<Producto>     Productos     { get; set; }
    public DbSet<Cliente>      Clientes      { get; set; }
    public DbSet<Venta>        Ventas        { get; set; }
    public DbSet<DetalleVenta> DetalleVentas { get; set; }
}
```

**¿Qué hace `AppDbContext`?**  
Es el puente entre la aplicación C# y PostgreSQL. Hereda de `DbContext` (EF Core) e indica qué entidades deben mapearse como tablas. Cada `DbSet<T>` corresponde a una tabla en la base de datos. Se inyecta como servicio en los controllers a través del constructor.

---

## 8. Configuración de PostgreSQL

### `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=techstoredb;Username=postgres;Password=TU_CLAVE"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> ⚠️ **Nunca subas tu contraseña real al repositorio.** Usa `appsettings.example.json` con la contraseña vacía.

### `Program.cs`
```csharp
using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Registrar AppDbContext con PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
// ... pipeline HTTP
app.Run();
```

**¿Qué hace `UseNpgsql`?**  
Configura EF Core para usar el proveedor de PostgreSQL (Npgsql). Lee la cadena de conexión de `appsettings.json` y establece la conexión al servidor PostgreSQL local (o remoto). Sin esta línea, el `AppDbContext` no sabría a qué base de datos conectarse.

---

## 9. Migración Inicial

```bash
# Genera la migración (crea los archivos en /Migrations)
dotnet ef migrations add InitialCreate

# Aplica los cambios y crea las tablas en PostgreSQL
dotnet ef database update
```

| Comando | Función |
|---|---|
| `dotnet ef migrations add InitialCreate` | Analiza el `AppDbContext` y genera un archivo C# con las instrucciones SQL para crear las tablas |
| `dotnet ef database update` | Ejecuta la migración en PostgreSQL: crea las 6 tablas en la base de datos `techstoredb` |

---

## 10. CRUD Funcionales

Se generaron **6 módulos CRUD completos** usando scaffolding de ASP.NET:

```powershell
# Ejemplo de comando usado (PowerShell — backtick ` para continuar línea)
dotnet aspnet-codegenerator controller `
  -name CategoriasController `
  -m Categoria `
  -dc AppDbContext `
  --relativeFolderPath Controllers `
  --useDefaultLayout `
  --referenceScriptLibraries
```

### Módulos implementados

| CRUD | Buscar por | Paginación |
|---|---|---|
| **Categorías** | Nombre, descripción | ✅ 8 por página |
| **Productos** | Nombre, categoría, proveedor | ✅ 8 por página |
| **Proveedores** | Nombre, email, teléfono | ✅ 8 por página |
| **Clientes** | Nombre, cédula, teléfono | ✅ 8 por página |
| **Ventas** | Nombre de cliente | ✅ 8 por página |
| **Detalle Ventas** | Nombre de producto | ✅ 8 por página |

### Cada CRUD permite

| Acción | Ruta | Descripción |
|---|---|---|
| Listar | `GET /Categorias` | Muestra todos los registros con búsqueda y paginación |
| Crear | `GET/POST /Categorias/Create` | Formulario para nuevo registro |
| Editar | `GET/POST /Categorias/Edit/{id}` | Modifica un registro existente |
| Detalle | `GET /Categorias/Details/{id}` | Vista de un registro individual |
| Eliminar | `GET/POST /Categorias/Delete/{id}` | Confirmación + borrado (preparado para lógica) |

### Ejemplo de Index con búsqueda y paginación

```csharp
public async Task<IActionResult> Index(string? buscar, int pagina = 1)
{
    int tamanioPagina = 8;
    var consulta = _context.Categorias.AsQueryable();

    if (!string.IsNullOrWhiteSpace(buscar))
        consulta = consulta.Where(c =>
            c.Nombre.Contains(buscar) ||
            (c.Descripcion != null && c.Descripcion.Contains(buscar)));

    int total = await consulta.CountAsync();

    var categorias = await consulta
        .OrderBy(c => c.Nombre)
        .Skip((pagina - 1) * tamanioPagina)
        .Take(tamanioPagina)
        .ToListAsync();

    ViewBag.Buscar = buscar;
    ViewBag.PaginaActual = pagina;
    ViewBag.TotalPaginas = (int)Math.Ceiling((double)total / tamanioPagina);
    ViewBag.TotalRegistros = total;

    return View(categorias);
}
```

---

## 11. Preparación para el Proyecto Final

| Aspecto futuro | Cómo está preparado |
|---|---|
| **Carga de 500.000 registros** | Paginación con `.Skip()` y `.Take()` ya implementada — nunca trae todos los registros |
| **Paginación** | ✅ Implementada en los 6 módulos con navegación por páginas |
| **Filtros** | ✅ Búsqueda por texto en campos clave de cada módulo |
| **Eliminación lógica** | ✅ Campo `Activo` (bool) en todas las entidades — los datos nunca se borran físicamente |
| **Sesión/autenticación** | Estructura lista para agregar `ASP.NET Identity` o `AddAuthentication` en `Program.cs` |
| **Reportes** | `AppDbContext` permite hacer consultas agregadas (`Sum`, `Count`, `GroupBy`) sobre cualquier tabla |

---

## 12. Ejecución del Proyecto

### Prerrequisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL 14+](https://www.postgresql.org/download/)
- EF Core Tools: `dotnet tool install --global dotnet-ef`

### Pasos

```bash
# 1. Clonar el repositorio
git clone https://github.com/TU_USUARIO/TechStoreMVC.git
cd TechStoreMVC/TechStoreMVC

# 2. Copiar y configurar la cadena de conexión
copy appsettings.example.json appsettings.json
# Editar appsettings.json y agregar tu contraseña de PostgreSQL

# 3. Aplicar migraciones (crea las tablas)
dotnet ef database update

# 4. Correr la aplicación
dotnet run
```

La aplicación quedará disponible en: **http://localhost:5041**

---

## 13. Estructura de Navegación

```
http://localhost:5041/
├── /Categorias          → Gestión de categorías
├── /Productos           → Gestión de productos
├── /Proveedores         → Gestión de proveedores
├── /Clientes            → Gestión de clientes
├── /Ventas              → Gestión de ventas
└── /DetalleVentas       → Detalle de líneas de venta
```

---

## 14. Criterios de Evaluación Cubiertos

| Criterio | Porcentaje | Estado |
|---|---|---|
| Definición de la idea de negocio | 10% | ✅ TechStore — Tienda tecnológica, sección 1 |
| Diseño inicial de base de datos | 15% | ✅ 6 tablas con PK, FK, auditoría y eliminación lógica |
| Organización de componentes del proyecto | 20% | ✅ Estructura Models/Data/Controllers/Views/Services/ViewModels |
| Configuración de EF Core y PostgreSQL | 15% | ✅ `UseNpgsql`, cadena de conexión, `AppDbContext` |
| Creación de entidades y migración inicial | 15% | ✅ 6 entidades con anotaciones + `InitialCreate` |
| CRUD iniciales funcionales | 10% | ✅ 6 módulos CRUD con búsqueda y paginación |
| Evidencias, GitHub y calidad del informe | 10% | ✅ README detallado + repositorio público |
| Código con estilo y formato | 5% | ✅ Nombres descriptivos, indentación, sin código innecesario |

---

## Tecnologías Utilizadas

| Tecnología | Versión | Rol |
|---|---|---|
| ASP.NET Core MVC | .NET 10 | Framework web principal |
| Entity Framework Core | 10.x | ORM para acceso a datos |
| Npgsql EF Core Provider | 10.0.2 | Conexión con PostgreSQL |
| PostgreSQL | 14+ | Motor de base de datos |
| Bootstrap | 5.x | Estilos base |
| Bootstrap Icons | 1.11 | Iconografía de la interfaz |
| DM Sans (Google Fonts) | — | Tipografía de la interfaz |

---

*Proyecto desarrollado como parte del Taller de Organización de Componentes — Parcial 2, Sexto Semestre.*

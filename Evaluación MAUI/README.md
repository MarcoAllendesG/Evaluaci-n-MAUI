# Sistema de Gestión e Inventario de Bodega (.NET MAUI)

Aplicación móvil multiplataforma nativa desarrollada en **.NET MAUI** para la correcta gestión de inventario en bodega. Permite administrar un catálogo de productos, revisar alertas de stock crítico en tiempo real mediante consultas LINQ, además de registrar movimientos de entrada de stock y salida de mercancía con persistencia relacional local.

---

## 1. Arquitectura y Patrón MVVM Estricto

El proyecto sigue una separación rigurosa de responsabilidades utilizando el patrón **Model-View-ViewModel (MVVM) bastante parecida a lo visto en ASP.NET ** respaldado por `CommunityToolkit.Mvvm` y `CommunityToolkit.Maui`:

* **`/Models`**: Entidades relacionales mapeadas con atributos de `sqlite-net-pcl` (`[Table]`, `[PrimaryKey]`, `[AutoIncrement]`, `[Indexed]`, `[Unique]`) y propiedades calculadas (`[Ignore]`) para estados visuales de stock.
* **`/Services`**: Contiene `DatabaseService.cs`, encargado de la conexión asíncrona (`SQLiteAsyncConnection`), creación automática de tablas, integridad referencial, operaciones CRUD y precarga de datos semilla.
* **`/ViewModels`**: Contiene `BaseViewModel`, `DashboardViewModel`, `ProductosViewModel`, `ProductoFormViewModel` y `ProductoDetailViewModel`. Gestiona el estado de la interfaz mediante `ObservableObject`, comandos `[RelayCommand]`, consultas LINQ dinámicas, validaciones defensivas y diálogos nativos (`DisplayAlert`).
* **`/Views`**: Vistas XAML (`DashboardPage`, `ProductosPage`, `ProductoFormPage`, `ProductoDetailPage`) con **Code-Behind limpio** (restringido exclusivamente a `InitializeComponent()`, asignación de `BindingContext` e inicialización en `OnAppearing()`).

---

## 2. Diagrama Entidad-Relación (DER)

El modelo relacional consta de **4 tablas vinculadas** mediante claves foráneas con cardinalidad **1 a N** (dos tablas maestras/catálogo y dos tablas operativas/transaccionales):

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUCTOS : "clasifica (1:N)"
    PROVEEDORES ||--o{ PRODUCTOS : "abastece (1:N)"
    PRODUCTOS ||--o{ MOVIMIENTOS_INVENTARIO : "registra (1:N)"

    CATEGORIAS {
        int IdCategoria PK "AutoIncrement"
        string Nombre "NotNull, Max(100)"
        string Descripcion "Max(250)"
        bool EsActiva "Default: true"
    }

    PROVEEDORES {
        int IdProveedor PK "AutoIncrement"
        string NombreEmpresa "NotNull, Max(150)"
        string TelefonoContacto "Max(50)"
        string Correo "Max(120)"
    }

    PRODUCTOS {
        int IdProducto PK "AutoIncrement"
        string CodigoSKU UK "Unique, NotNull"
        string Nombre "NotNull, Max(150)"
        string Notas "Max(300)"
        decimal PrecioUnitario "NotNull"
        int StockActual "NotNull"
        int StockMinimo "NotNull"
        bool EstaActivo "Default: true"
        int IdCategoria FK "Indexed -> Categorias"
        int IdProveedor FK "Indexed -> Proveedores"
    }

    MOVIMIENTOS_INVENTARIO {
        int IdMovimiento PK "AutoIncrement"
        string TipoMovimiento "Entrada | Salida"
        int Cantidad "NotNull"
        datetime FechaMovimiento "NotNull"
        string Observaciones "Max(250)"
        int IdProducto FK "Indexed -> Productos"
    }
```

---

## 3. Configuración de Base de Datos (SQLite Local)

* **Motor de Persistencia:** SQLite Local mediante `sqlite-net-pcl` (operaciones 100% asíncronas con `async/await`).
* **Nombre del Archivo:** `bodega_inventario.db3`
* **Ruta Física Dinámica:** `Path.Combine(FileSystem.AppDataDirectory, "bodega_inventario.db3")`
  * **Android:** `/data/user/0/com.companyname.evaluacionmaui/files/bodega_inventario.db3`
  * **Windows:** `C:\Users\<Usuario>\AppData\Local\Packages\<PackageId>\LocalState\bodega_inventario.db3`
* **Banderas de Conexión:** `SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache`
* **Reglas de Integridad Referencial:**
  * Validación previa de códigos `SKU` duplicados antes de insertar o actualizar.
  * Bloqueo de movimientos de salida si `Cantidad > StockActual` para evitar inventarios negativos.
  * Eliminación en cascada controlada de `MovimientosInventario` al eliminar un `Producto`.

---

## 4. Datos Semilla Precargados (Seed Data)

Al iniciar la aplicación por primera vez, `DatabaseService.SeedDataAsync()` verifica si la tabla `Categorias` está vacía. De ser así, inserta automáticamente los siguientes registros de prueba para permitir la navegación inmediata:

### A. Categorías (Tabla Maestra 1)

| ID | Nombre | Descripción | Activa |
| :--- | :--- | :--- | :--- |
| 1 | Electrónica | Computadores, consolas y accesorios | Sí |
| 2 | Herramientas | Todo tipo de maquinaria y equipo de construcción o industrial | Sí |
| 3 | Insumos de Embalaje | Cajas, cintas y material de oficina | Sí |

### B. Proveedores (Tabla Maestra 2)

| ID | Nombre Empresa | Teléfono Contacto | Correo |
| :--- | :--- | :--- | :--- |
| 1 | TechandFun S.A. | +56 9 8765 4321 | ventas@techandfun.cl |
| 2 | Ferretería Toro del Norte | +56 9 7654 3210 | contacto@ferretoro.cl |
| 3 | Empaques embalajon | +56 9 6543 2109 | pedidos@empaquesembalajon.cl |

### C. Productos (Tabla Operativa 1)

| SKU | Nombre | Precio Unitario | Stock Actual | Stock Mínimo | Estado Inicial |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `ELEC-001` | Monitor OLED 27 Pulgadas | $300.000 | 15 | 5 | Stock Óptimo |
| `ELEC-002` | Teclado Mecánico Inalámbrico | $45.000 | 3 | 5 | **Stock Crítico** |
| `HERR-105` | Taladro de 1000 revoluciones | $77.000 | 8 | 4 | Stock Óptimo |
| `EMB-302` | Huincha Aisladora | $12.500 | 2 | 10 | **Stock Crítico** |
| `ELEC-005` | PlayStation 5 | $650.000 | 40 | 10 | Stock Óptimo |

### D. Movimientos de Inventario (Tabla Operativa 2)
1. **Entrada** (+15 unid.) — *Monitor OLED 27 Pulgadas* — Recepción orden de compra #101.
2. **Entrada** (+10 unid.) — *Teclado Mecánico Inalámbrico* — Ingreso inicial de bodega.
3. **Salida** (-7 unid.) — *Teclado Mecánico Inalámbrico* — Despacho a sucursal centro.
4. **Entrada** (+8 unid.) — *Taladro de 1000 revoluciones* — Reposición mensual.

---

## 5. Instrucciones de Ejecución y Pruebas

1. Abrir la solución `Evaluación MAUI.sln` en **Visual Studio 2022** (con la carga de trabajo *.NET Multi-platform App UI development* instalada).
2. Restaurar los paquetes NuGet (`CommunityToolkit.Mvvm`, `CommunityToolkit.Maui` y `sqlite-net-pcl`).
3. Seleccionar el destino de ejecución (**Windows Machine** o **Emulador Android**).
4. Compilar y ejecutar con `F5`. La base de datos se creará y poblará automáticamente en el primer arranque.

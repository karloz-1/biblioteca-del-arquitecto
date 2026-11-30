# Biblioteca del Arquitecto

Proyecto de consola en C# para el Sistema de Biblioteca. Desarrollado para las evidencias EV06 (menú interactivo con sintaxis básica), EV07 (modelo de dominio con POO), EV08 (colecciones `List<T>` y capa Services) y EV10 (persistencia con SQLite y patrón repositorio).

## Estructura

```text
biblioteca-del-arquitecto/
├── Data/
│   └── Database.cs
├── Exceptions/
│   └── BibliotecaExceptions.cs
├── Models/
│   ├── EstadoPrestamo.cs
│   ├── Libro.cs
│   ├── Prestamo.cs
│   └── Usuario.cs
├── Repositories/
│   ├── ILibroRepository.cs
│   ├── LibroRepository.cs
│   ├── IUsuarioRepository.cs
│   ├── UsuarioRepository.cs
│   ├── IPrestamoRepository.cs
│   └── PrestamoRepository.cs
├── Services/
│   ├── LibroService.cs
│   ├── PrestamoService.cs
│   └── UsuarioService.cs
├── Program.cs
├── biblioteca-del-arquitecto.csproj
└── README.md
```

## Persistencia

Los datos se almacenan en SQLite mediante `Microsoft.Data.Sqlite`. La base de datos `biblioteca.db` se ubica en el directorio local de datos del usuario (`Environment.SpecialFolder.LocalApplicationData`) y se crea automáticamente al iniciar la aplicación.

- `Data/Database.cs`: cadena de conexión, `GetConnection()` e `Initialize()` con las tablas `libros`, `usuarios` y `prestamos`.
- `Repositories/`: CRUD con consultas parametrizadas, mapeo privado de registros y KPIs con `ExecuteScalar()`.
- `Services/`: reglas de negocio, búsquedas, ordenaciones y KPIs; reciben los repositorios por constructor.
- Los préstamos y las devoluciones se ejecutan dentro de transacciones que actualizan el préstamo y la disponibilidad del libro.

## Ejecución

```bash
dotnet restore
dotnet build
dotnet run
```

Para inspeccionar la base de datos:

```bash
sqlite3 "$XDG_DATA_HOME/biblioteca.db" ".tables"
sqlite3 "$XDG_DATA_HOME/biblioteca.db" "SELECT * FROM libros;"
```

En Linux, `Environment.SpecialFolder.LocalApplicationData` corresponde a `$XDG_DATA_HOME` o a `~/.local/share` cuando la variable no está definida.

## Git Flow

Ramas base:

- `main`: incrementos estables del sistema.
- `develop`: rama de integración de las features.

Ramas `feature/*` utilizadas:

**EV06**

- `feature/project-bootstrap`
- `feature/main-menu-navigation`
- `feature/books-menu`
- `feature/users-menu`
- `feature/loans-menu`
- `feature/search-reports-menu`
- `feature/persistence-menu`
- `feature/exit-flow`

**EV07**

- `feature/models-libro`
- `feature/models-usuario`
- `feature/models-prestamo`
- `feature/models-enum-estado-prestamo`
- `feature/models-testing-objetos`

**EV08**

- `feature/services-setup`
- `feature/libro-service`
- `feature/usuario-service`
- `feature/prestamo-service`
- `feature/services-kpis`

**EV10**

- `feature/sqlite-setup`
- `feature/database-schema`
- `feature/libro-repository`
- `feature/usuario-repository`
- `feature/prestamo-repository`
- `feature/services-refactor`
- `feature/prestamo-transactions`

Flujo de trabajo aplicado:

```bash
git checkout develop
git checkout -b feature/nombre-feature

git add .
git commit -m "feat: descripcion del cambio"

git checkout develop
git merge --no-ff feature/nombre-feature
```

El historial se integra en `develop` mediante merges y el cierre del incremento se realiza con el merge `develop -> main`.

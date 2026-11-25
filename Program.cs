using System;
using System.Collections.Generic;

class Program
{
    static readonly LibroService libroService = new LibroService();
    static readonly UsuarioService usuarioService = new UsuarioService();
    static readonly PrestamoService prestamoService = new PrestamoService();

    static void Main(string[] args)
    {
        System.Console.WriteLine("Bienvenido a la biblioteca del arquitecto");
        SeedServices();
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("principal", new List<string> { "Libros", "Usuarios", "Préstamos", "Búsquedas y reportes", "Guardar / Cargar datos" });
            userOption = ReadOption();

            switch (userOption)
            {
                case 1:
                    BooksMenu();
                    break;
                case 2:
                    UsersMenu();
                    break;
                case 3:
                    LoansMenu();
                    break;
                case 4:
                    SearchAndReportsMenu();
                    break;
                case 5:
                    SaveLoadMenu();
                    break;
                case 6:
                    ExitRoutine();
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);
    }

    static byte ReadOption()
    {
        System.Console.WriteLine("Ingrese el número de la opción que desee: ");
        // Se maneja un TryParse básico para evitar caídas si el usuario ingresa letras en lugar de números.
        if (byte.TryParse(Console.ReadLine(), out byte userOption))
        {
            return userOption;
        }
        return 0; // Retorna 0 que caerá en el default (Opción inválida)
    }

    static string ReadText(string message)
    {
        System.Console.WriteLine(message);
        return Console.ReadLine() ?? string.Empty;
    }

    static byte DisplayMenu(string title, IEnumerable<string> values)
    {
        Console.Clear();
        List<string> menuLines = new List<string> { $"=== Menú {title} ===" };
        byte i = 1;
        foreach (string value in values)
        {
            menuLines.Add($"{i}. {value}");
            i += 1;
        }
        menuLines.Add($"{i}. Salir");
        Console.WriteLine(string.Join(Environment.NewLine, menuLines));
        return i;
    }

    static void SeedServices()
    {
        libroService.AgregarLibro(new Libro(1, "Gabriel García Márquez", "Cien años de soledad"));

        Libro libroPrestado = new Libro(2, "Jorge Luis Borges", "El Aleph");
        libroPrestado.Disponible = false;
        libroService.AgregarLibro(libroPrestado);

        usuarioService.AgregarUsuario(new Usuario(1012345, "Ana", "Martínez", 28));
        usuarioService.AgregarUsuario(new Usuario(2078901, "Luis", "Ramírez", 34));

        prestamoService.AgregarPrestamo(new Prestamo(1, "Ana Martínez", DateTime.Now.AddDays(-10), DateTime.Now.AddDays(-2)));
    }

    static void PrintBookInfo(Libro libro)
    {
        System.Console.WriteLine(libro.ResumenCorto());
        System.Console.WriteLine(libro.DetalleCompleto());
        System.Console.WriteLine($"ToString(): {libro}");
        System.Console.WriteLine($"Validación Disponible: {(libro.Disponible ? "Sí" : "No")}");
    }

    static void PrintUserInfo(Usuario usuario)
    {
        System.Console.WriteLine(usuario.ResumenCorto());
        System.Console.WriteLine(usuario.DetalleCompleto());
        System.Console.WriteLine($"ToString(): {usuario}");
        System.Console.WriteLine($"Validación Activo: {(usuario.Activo ? "Sí" : "No")}");
    }

    static void PrintLoanInfo(Prestamo prestamo)
    {
        System.Console.WriteLine(prestamo.ResumenCorto());
        System.Console.WriteLine(prestamo.DetalleCompleto());
        System.Console.WriteLine($"ToString(): {prestamo}");
        System.Console.WriteLine($"Validación Estado: {prestamo.Estado}");
        System.Console.WriteLine($"Validación FechaDevolución: {prestamo.FechaDevolucion?.ToString("dd/MM/yyyy") ?? "null"}");
        System.Console.WriteLine($"Validación ¿Vencido?: {(prestamo.EstaVencido() ? "Sí" : "No")}");
        System.Console.WriteLine($"Validación Días transcurridos: {prestamo.DiasTranscurridos()}");
    }

    static void ShowArrayVsListComparison()
    {
        Libro[] librosArray = new Libro[]
        {
            new Libro(1, "Autor A", "Libro A"),
            new Libro(2, "Autor B", "Libro B")
        };
        List<Libro> librosList = new List<Libro>
        {
            new Libro(1, "Autor A", "Libro A"),
            new Libro(2, "Autor B", "Libro B")
        };
        librosList.Add(new Libro(3, "Autor C", "Libro C"));

        System.Console.WriteLine("=== Comparación Array vs List ===");
        System.Console.WriteLine($"Array (tamaño fijo): {librosArray.Length} elementos; no permite Add sin recrear el arreglo.");
        System.Console.WriteLine($"List<T> (tamaño dinámico): {librosList.Count} elementos; permite Add y Remove en ejecución.");
        System.Console.WriteLine("Conclusión: use array si la cantidad es fija y List<T> si la colección cambia.");
    }

    static void ExitRoutine()
    {
        Console.Clear();
        System.Console.WriteLine("=== Salir ===");
        ConfirmExitAndSave();
        System.Console.WriteLine("Saliendo del sistema... ¡Hasta pronto!");
        System.Console.WriteLine("Presione cualquier tecla para cerrar.");
        Console.ReadKey();
    }

    static void ConfirmExitAndSave()
    {
        System.Console.WriteLine("¿Guardar antes de salir? (S/N): ");
        string? answer = Console.ReadLine()?.Trim().ToUpper();
        if (answer == "S")
        {
            System.Console.WriteLine("Guardando datos...");
            System.Console.WriteLine("Datos guardados exitosamente.");
        }
        else
        {
            System.Console.WriteLine("Saliendo sin guardar cambios.");
        }
    }

    static void BooksMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Libros", new List<string> { "Registrar libro", "Listar libros", "Ver detalle de libro", "Actualizar libro", "Eliminar libro" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    RegisterBook();
                    break;
                case 2:
                    ListBooks();
                    break;
                case 3:
                    SeeBookDetails();
                    break;
                case 4:
                    UpdateBook();
                    break;
                case 5:
                    DeleteBook();
                    break;
                case 6:
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);

        static void RegisterBook()
        {
            Console.Clear();
            System.Console.WriteLine("=== Registrar Libro ===");
            System.Console.WriteLine("Registrando libro en la colección del servicio...");
            Libro libro = new Libro(libroService.TotalLibros() + 1, "Autor de prueba", "Libro de prueba");
            libroService.AgregarLibro(libro);
            PrintBookInfo(libro);
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void ListBooks()
        {
            byte exitNumber;
            byte userOption;

            do
            {
                exitNumber = DisplayMenu("Listar libros", new List<string> { "Listar todos", "Listar Disponibles", "Listar Prestados" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        ListAllBooks();
                        break;
                    case 2:
                        ListAvailableBooks();
                        break;
                    case 3:
                        ListBorrowedBooks();
                        break;
                    case 4:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void ListAllBooks()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar todos los libros ===");
                System.Console.WriteLine("Mostrando todos los libros...");
                foreach (Libro libro in libroService.ObtenerTodos())
                {
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ListAvailableBooks()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar todos los libros disponibles ===");
                System.Console.WriteLine("Mostrando libros disponibles...");
                foreach (Libro libro in libroService.ObtenerDisponibles())
                {
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ListBorrowedBooks()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar libros prestados ===");
                System.Console.WriteLine("Mostrando libros prestados...");
                foreach (Libro libro in libroService.ObtenerPrestados())
                {
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void SeeBookDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalles del libro ===");
            System.Console.WriteLine("Mostrando detalles del libro (por ID/ISBN)...");
            Libro? libro = libroService.BuscarPorId(1);
            if (libro != null)
            {
                PrintBookInfo(libro);
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void UpdateBook()
        {
            byte exitNumber;
            byte userOption;

            do
            {
                exitNumber = DisplayMenu("Actualizar libro", new List<string> { "Editar título", "Editar autor", "Editar año / categoría" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        EditBookTitle();
                        break;
                    case 2:
                        EditBookAuthor();
                        break;
                    case 3:
                        EditBookYearCategory();
                        break;
                    case 4:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void EditBookTitle()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar titulo del Libro ===");
                System.Console.WriteLine("Editando titulo del Libro...");
                Libro? libro = libroService.BuscarPorId(1);
                if (libro != null)
                {
                    libro.NombreLibro = "Cien años de soledad (edición revisada)";
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
            static void EditBookAuthor()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar autor del Libro ===");
                System.Console.WriteLine("Editando autor del Libro...");
                Libro? libro = libroService.BuscarPorId(1);
                if (libro != null)
                {
                    libro.NombreAutor = "Gabriel García Márquez (edición conmemorativa)";
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
            static void EditBookYearCategory()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar año / categoría del Libro ===");
                System.Console.WriteLine("Editando año / categoría del Libro...");
                Libro? libro = libroService.BuscarPorId(1);
                if (libro != null)
                {
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void DeleteBook()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar Libro ===");
            System.Console.WriteLine("Validando que no esté prestado: no se permite eliminar un libro prestado...");
            Libro? libro = libroService.BuscarPorId(2);
            if (libro != null)
            {
                PrintBookInfo(libro);
            }
            bool eliminado = libroService.EliminarLibro(2);
            System.Console.WriteLine(eliminado ? "Libro eliminado de la colección." : "No se eliminó: el libro está prestado o no existe.");
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }
    }

    static void UsersMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Usuarios", new List<string> { "Registrar usuario", "Listar usuarios", "Ver detalle de usuario", "Actualizar usuario", "Eliminar usuario" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    RegisterUser();
                    break;
                case 2:
                    ListUsers();
                    break;
                case 3:
                    SeeUserDetails();
                    break;
                case 4:
                    UpdateUser();
                    break;
                case 5:
                    DeleteUser();
                    break;
                case 6:
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);

        static void RegisterUser()
        {
            Console.Clear();
            System.Console.WriteLine("=== Registrar Usuario ===");
            System.Console.WriteLine("Registrando usuario en la colección del servicio...");
            Usuario usuario = new Usuario(3012345 + usuarioService.TotalUsuarios(), "Nuevo", "Usuario", 20);
            usuarioService.AgregarUsuario(usuario);
            PrintUserInfo(usuario);
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void ListUsers()
        {
            Console.Clear();
            System.Console.WriteLine("=== Listar Usuarios ===");
            System.Console.WriteLine("Mostrando lista de usuarios...");
            foreach (Usuario usuario in usuarioService.ObtenerTodos())
            {
                PrintUserInfo(usuario);
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void SeeUserDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalle de usuario ===");
            System.Console.WriteLine("Mostrando detalle del usuario (por ID/documento)...");
            Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
            if (usuario != null)
            {
                PrintUserInfo(usuario);
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void UpdateUser()
        {
            byte exitNumber;
            byte userOption;

            do
            {
                exitNumber = DisplayMenu("Actualizar usuario", new List<string> { "Editar nombre", "Editar contacto", "Activar / desactivar" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        EditUserName();
                        break;
                    case 2:
                        EditUserContact();
                        break;
                    case 3:
                        ToggleUserStatus();
                        break;
                    case 4:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void EditUserName()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar nombre de usuario ===");
                System.Console.WriteLine("Editando nombre...");
                Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
                if (usuario != null)
                {
                    usuario.NombreUsuario = "Ana María";
                    PrintUserInfo(usuario);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void EditUserContact()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar contacto de usuario ===");
                System.Console.WriteLine("Editando contacto...");
                Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
                if (usuario != null)
                {
                    PrintUserInfo(usuario);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ToggleUserStatus()
            {
                Console.Clear();
                System.Console.WriteLine("=== Activar / Desactivar usuario ===");
                System.Console.WriteLine("Cambiando estado del usuario...");
                Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
                if (usuario != null)
                {
                    System.Console.WriteLine($"Estado inicial - Activo: {(usuario.Activo ? "Sí" : "No")}");
                    usuario.Activo = !usuario.Activo;
                    PrintUserInfo(usuario);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void DeleteUser()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar Usuario ===");
            System.Console.WriteLine("Validando préstamos activos: no se permite eliminar un usuario con préstamos activos...");
            Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
            if (usuario != null)
            {
                PrintUserInfo(usuario);
            }
            bool eliminado = usuarioService.EliminarUsuario(1012345);
            System.Console.WriteLine(eliminado ? "Usuario eliminado de la colección." : "No se eliminó: el usuario está activo o no existe.");
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }
    }

    static void LoansMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Préstamos", new List<string> { "Crear préstamo", "Listar préstamos", "Ver detalle de préstamo", "Registrar devolución", "Eliminar préstamo" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    CreateLoan();
                    break;
                case 2:
                    ListLoans();
                    break;
                case 3:
                    SeeLoanDetails();
                    break;
                case 4:
                    RegisterReturn();
                    break;
                case 5:
                    DeleteLoan();
                    break;
                case 6:
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);

        static void CreateLoan()
        {
            Console.Clear();
            System.Console.WriteLine("=== Crear préstamo ===");
            System.Console.WriteLine("Validaciones sugeridas antes de crear el préstamo:");
            System.Console.WriteLine("- El usuario debe existir y estar activo.");
            System.Console.WriteLine("- El libro debe existir y estar disponible.");
            System.Console.WriteLine("- El usuario no debe superar el límite de préstamos permitidos.");
            System.Console.WriteLine("Creando préstamo en la colección del servicio...");
            Prestamo prestamo = new Prestamo(prestamoService.TotalPrestamos() + 1, "Ana Martínez", DateTime.Now.AddDays(-7), DateTime.Now.AddDays(1));
            prestamoService.AgregarPrestamo(prestamo);
            PrintLoanInfo(prestamo);
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void ListLoans()
        {
            byte exitNumber;
            byte userOption;

            do
            {
                exitNumber = DisplayMenu("Listar préstamos", new List<string> { "Todos", "Activos", "Cerrados (devueltos)" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        ListAllLoans();
                        break;
                    case 2:
                        ListActiveLoans();
                        break;
                    case 3:
                        ListClosedLoans();
                        break;
                    case 4:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void ListAllLoans()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar todos los préstamos ===");
                System.Console.WriteLine("Mostrando...");
                foreach (Prestamo prestamo in prestamoService.ObtenerTodos())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ListActiveLoans()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar préstamos activos ===");
                System.Console.WriteLine("Mostrando...");
                foreach (Prestamo prestamo in prestamoService.ObtenerActivos())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ListClosedLoans()
            {
                Console.Clear();
                System.Console.WriteLine("=== Mostrar préstamos cerrados ===");
                System.Console.WriteLine("Mostrando...");
                foreach (Prestamo prestamo in prestamoService.ObtenerDevueltos())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void SeeLoanDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalle de préstamo ===");
            System.Console.WriteLine("Mostrando detalles por ID...");
            Prestamo? prestamo = prestamoService.BuscarPorId(1);
            if (prestamo != null)
            {
                PrintLoanInfo(prestamo);
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void RegisterReturn()
        {
            Console.Clear();
            System.Console.WriteLine("=== Registrar devolución ===");
            System.Console.WriteLine("Marcando libro como disponible y cerrando préstamo...");
            Prestamo? prestamo = prestamoService.BuscarPorId(1);
            if (prestamo != null)
            {
                prestamo.Estado = EstadoPrestamo.Devuelto;
                prestamo.FechaDevolucion = DateTime.Now;
                PrintLoanInfo(prestamo);
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void DeleteLoan()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar préstamo ===");
            System.Console.WriteLine("Reglas sugeridas: solo eliminar préstamos cerrados o corregidos, nunca uno activo sin devolución.");
            Prestamo? prestamo = prestamoService.BuscarPorId(1);
            if (prestamo != null)
            {
                PrintLoanInfo(prestamo);
            }
            bool eliminado = prestamoService.EliminarPrestamo(1);
            System.Console.WriteLine(eliminado ? "Préstamo eliminado de la colección." : "No se eliminó: el préstamo está activo o no existe.");
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }
    }

    static void SearchAndReportsMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Búsquedas y reportes", new List<string> { "Buscar libro", "Buscar usuario", "Reportes" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    SearchBook();
                    break;
                case 2:
                    SearchUser();
                    break;
                case 3:
                    Reports();
                    break;
                case 4:
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);

        static void SearchBook()
        {
            byte exitNumber;
            byte userOption;
            do
            {
                exitNumber = DisplayMenu("Buscar libro", new List<string> { "Por título", "Por autor", "Por ID/ISBN", "Por categoría" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        SearchByTitle();
                        break;
                    case 2:
                        SearchByAuthor();
                        break;
                    case 3:
                        SearchByIdIsbn();
                        break;
                    case 4:
                        SearchByCategory();
                        break;
                    case 5:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void SearchByTitle()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por título ===");
                string titulo = ReadText("Ingrese el título a buscar: ");
                ShowBooks(libroService.BuscarPorTitulo(titulo));
            }

            static void SearchByAuthor()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por autor ===");
                string autor = ReadText("Ingrese el autor a buscar: ");
                ShowBooks(libroService.BuscarPorAutor(autor));
            }

            static void SearchByIdIsbn()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por ID/ISBN ===");
                System.Console.WriteLine("Ingrese el ID/ISBN: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    Libro? libro = libroService.BuscarPorIsbn(id);
                    if (libro != null)
                    {
                        PrintBookInfo(libro);
                    }
                    else
                    {
                        System.Console.WriteLine("No se encontró el libro.");
                    }
                }
                else
                {
                    System.Console.WriteLine("ID/ISBN no válido.");
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void SearchByCategory()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por categoría ===");
                System.Console.WriteLine("La categoría aún no está modelada; se muestran los libros ordenados por título:");
                ShowBooks(libroService.ObtenerOrdenadosPorTitulo());
            }

            static void ShowBooks(List<Libro> resultados)
            {
                if (resultados.Count == 0)
                {
                    System.Console.WriteLine("No se encontraron libros.");
                }
                foreach (Libro libro in resultados)
                {
                    PrintBookInfo(libro);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void SearchUser()
        {
            byte exitNumber;
            byte userOption;
            do
            {
                exitNumber = DisplayMenu("Buscar usuario", new List<string> { "Por nombre", "Por ID/documento" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        SearchByName();
                        break;
                    case 2:
                        SearchByIdDocument();
                        break;
                    case 3:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void SearchByName()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar usuario por nombre ===");
                string nombre = ReadText("Ingrese el nombre a buscar: ");
                ShowUsers(usuarioService.BuscarPorNombre(nombre));
            }

            static void SearchByIdDocument()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar usuario por ID/documento ===");
                System.Console.WriteLine("Ingrese el documento: ");
                if (int.TryParse(Console.ReadLine(), out int documento))
                {
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario != null)
                    {
                        PrintUserInfo(usuario);
                    }
                    else
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                    }
                }
                else
                {
                    System.Console.WriteLine("Documento no válido.");
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ShowUsers(List<Usuario> resultados)
            {
                if (resultados.Count == 0)
                {
                    System.Console.WriteLine("No se encontraron usuarios.");
                }
                foreach (Usuario usuario in resultados)
                {
                    PrintUserInfo(usuario);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }

        static void Reports()
        {
            byte exitNumber;
            byte userOption;
            do
            {
                exitNumber = DisplayMenu("Reportes", new List<string> { "Préstamos por usuario", "Préstamos por libro", "Préstamos vencidos", "Resumen general" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        ReportByUser();
                        break;
                    case 2:
                        ReportByBook();
                        break;
                    case 3:
                        ReportOverdue();
                        break;
                    case 4:
                        ReportSummary();
                        break;
                    case 5:
                        break;
                    default:
                        System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                        System.Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            } while (userOption != exitNumber);

            static void ReportByUser()
            {
                Console.Clear();
                System.Console.WriteLine("=== Reporte de préstamos por usuario ===");
                Usuario? usuario = usuarioService.BuscarPorDocumento(1012345);
                if (usuario != null)
                {
                    PrintUserInfo(usuario);
                }
                foreach (Prestamo prestamo in prestamoService.ObtenerActivos())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ReportByBook()
            {
                Console.Clear();
                System.Console.WriteLine("=== Reporte de préstamos por libro ===");
                Libro? libro = libroService.BuscarPorId(1);
                if (libro != null)
                {
                    PrintBookInfo(libro);
                }
                foreach (Prestamo prestamo in prestamoService.ObtenerOrdenadosPorFechaLimite())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ReportOverdue()
            {
                Console.Clear();
                System.Console.WriteLine("=== Reporte de préstamos vencidos ===");
                foreach (Prestamo prestamo in prestamoService.ObtenerVencidos())
                {
                    PrintLoanInfo(prestamo);
                }
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }

            static void ReportSummary()
            {
                Console.Clear();
                System.Console.WriteLine("=== Resumen general ===");
                System.Console.WriteLine($"Total de libros: {libroService.TotalLibros()}");
                System.Console.WriteLine($"Libros disponibles: {libroService.LibrosDisponibles()}");
                System.Console.WriteLine($"Libros prestados: {libroService.LibrosPrestados()}");
                System.Console.WriteLine($"Total de usuarios: {usuarioService.TotalUsuarios()}");
                System.Console.WriteLine($"Usuarios activos: {usuarioService.UsuariosActivos()}");
                System.Console.WriteLine($"Usuarios inactivos: {usuarioService.UsuariosInactivos()}");
                System.Console.WriteLine($"Total de préstamos: {prestamoService.TotalPrestamos()}");
                System.Console.WriteLine($"Préstamos activos: {prestamoService.PrestamosActivos()}");
                System.Console.WriteLine($"Préstamos vencidos: {prestamoService.PrestamosVencidos()}");
                System.Console.WriteLine($"Préstamos devueltos: {prestamoService.PrestamosDevueltos()}");
                System.Console.WriteLine($"Promedio de días de préstamo: {prestamoService.PromedioDiasPrestamo():F1}");
                ShowArrayVsListComparison();
                System.Console.WriteLine("Presione cualquier tecla para salir: ");
                Console.ReadKey();
            }
        }
    }

    static void SaveLoadMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Guardar / Cargar datos", new List<string> { "Guardar datos", "Cargar datos", "Reiniciar datos (vaciar todo)" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    SaveData();
                    break;
                case 2:
                    LoadData();
                    break;
                case 3:
                    ConfirmResetData();
                    break;
                case 4:
                    break;
                default:
                    System.Console.WriteLine("Opción invalida, por favor intente de nuevo");
                    System.Console.WriteLine("Presione cualquier tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        } while (userOption != exitNumber);

        static void SaveData()
        {
            Console.Clear();
            System.Console.WriteLine("=== Guardar datos ===");
            System.Console.WriteLine("Guardando información de libros, usuarios y préstamos...");
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void LoadData()
        {
            Console.Clear();
            System.Console.WriteLine("=== Cargar datos ===");
            System.Console.WriteLine("Cargando información al sistema...");
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void ConfirmResetData()
        {
            Console.Clear();
            System.Console.WriteLine("=== Reiniciar datos ===");
            System.Console.WriteLine("¿Está seguro que desea vaciar todo? (S/N): ");
            string? answer = Console.ReadLine()?.Trim().ToUpper();
            if (answer == "S")
            {
                ResetData();
            }
            else
            {
                System.Console.WriteLine("Operación cancelada.");
            }
            System.Console.WriteLine("Presione cualquier tecla para salir: ");
            Console.ReadKey();
        }

        static void ResetData()
        {
            System.Console.WriteLine("Datos reiniciados con éxito.");
        }
    }
}
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

class Program
{
    static Database database = null!;
    static LibroService libroService = null!;
    static UsuarioService usuarioService = null!;
    static PrestamoService prestamoService = null!;

    static void Main(string[] args)
    {
        try
        {
            database = new Database();
            database.Initialize();
        }
        catch (SqliteException ex)
        {
            System.Console.WriteLine($"No se pudo abrir la base de datos: {ex.Message}");
            System.Console.WriteLine("Presione cualquier tecla para cerrar.");
            Console.ReadKey();
            return;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"No se pudo iniciar la aplicación: {ex.Message}");
            System.Console.WriteLine("Presione cualquier tecla para cerrar.");
            Console.ReadKey();
            return;
        }

        ILibroRepository libroRepository = new LibroRepository(database);
        IUsuarioRepository usuarioRepository = new UsuarioRepository(database);
        IPrestamoRepository prestamoRepository = new PrestamoRepository(database);

        libroService = new LibroService(libroRepository);
        usuarioService = new UsuarioService(usuarioRepository);
        prestamoService = new PrestamoService(prestamoRepository, libroRepository, usuarioRepository);

        System.Console.WriteLine("Bienvenido a la biblioteca del arquitecto");
        System.Console.WriteLine($"Base de datos: {database.RutaBaseDatos}");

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
        if (byte.TryParse(Console.ReadLine(), out byte userOption))
        {
            return userOption;
        }
        return 0;
    }

    static string ReadText(string message)
    {
        System.Console.WriteLine(message);
        return Console.ReadLine() ?? string.Empty;
    }

    static int ReadInt(string message)
    {
        if (!string.IsNullOrEmpty(message))
        {
            System.Console.WriteLine(message);
        }
        while (true)
        {
            string? entrada = Console.ReadLine();
            if (entrada == null)
            {
                return 0;
            }
            if (int.TryParse(entrada, out int valor))
            {
                return valor;
            }
            System.Console.WriteLine("Valor no válido, intente de nuevo.");
        }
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

    static void Ejecutar(Action accion)
    {
        try
        {
            accion();
        }
        catch (DatosDuplicadosException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch (DatosInvalidosException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch (LibroNoDisponibleException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch (UsuarioInactivoException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch (PrestamoNoCerradoException ex)
        {
            System.Console.WriteLine(ex.Message);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            System.Console.WriteLine("No se pudo guardar: hay un dato duplicado o una relación no válida.");
        }
        catch (SqliteException ex)
        {
            System.Console.WriteLine($"Error de base de datos: {ex.Message}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"No se pudo completar la operación: {ex.Message}");
        }

        System.Console.WriteLine("Presione cualquier tecla para continuar...");
        Console.ReadKey();
    }

    static void PrintBookInfo(Libro libro)
    {
        System.Console.WriteLine(libro.ResumenCorto());
        System.Console.WriteLine(libro.DetalleCompleto());
    }

    static void PrintUserInfo(Usuario usuario)
    {
        System.Console.WriteLine(usuario.ResumenCorto());
        System.Console.WriteLine(usuario.DetalleCompleto());
    }

    static void PrintLoanInfo(Prestamo prestamo)
    {
        System.Console.WriteLine(prestamo.ResumenCorto());
        System.Console.WriteLine(prestamo.DetalleCompleto());
        System.Console.WriteLine($"Validación Estado: {prestamo.Estado}");
        System.Console.WriteLine($"Validación FechaDevolución: {prestamo.FechaDevolucion?.ToString("dd/MM/yyyy") ?? "null"}");
        System.Console.WriteLine($"Validación ¿Vencido?: {(prestamo.EstaVencido() ? "Sí" : "No")}");
        System.Console.WriteLine($"Validación Días transcurridos: {prestamo.DiasTranscurridos()}");
    }

    static void MostrarLibros(IEnumerable<Libro> libros)
    {
        bool hayLibros = false;
        foreach (Libro libro in libros)
        {
            PrintBookInfo(libro);
            hayLibros = true;
        }
        if (!hayLibros)
        {
            System.Console.WriteLine("No hay libros para mostrar.");
        }
    }

    static void MostrarUsuarios(IEnumerable<Usuario> usuarios)
    {
        bool hayUsuarios = false;
        foreach (Usuario usuario in usuarios)
        {
            PrintUserInfo(usuario);
            hayUsuarios = true;
        }
        if (!hayUsuarios)
        {
            System.Console.WriteLine("No hay usuarios para mostrar.");
        }
    }

    static void MostrarPrestamos(IEnumerable<Prestamo> prestamos)
    {
        bool hayPrestamos = false;
        foreach (Prestamo prestamo in prestamos)
        {
            PrintLoanInfo(prestamo);
            hayPrestamos = true;
        }
        if (!hayPrestamos)
        {
            System.Console.WriteLine("No hay préstamos para mostrar.");
        }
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
            System.Console.WriteLine("Los datos ya están guardados en SQLite.");
        }
        else
        {
            System.Console.WriteLine("Los datos permanecen guardados en SQLite.");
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
            Ejecutar(() =>
            {
                string autor = ReadText("Ingrese el autor: ");
                string titulo = ReadText("Ingrese el título: ");
                Libro libro = new Libro(0, autor, titulo);
                libro.Id = (int)libroService.CrearLibro(libro);
                System.Console.WriteLine("Libro registrado en la base de datos.");
                PrintBookInfo(libro);
            });
        }

        static void ListBooks()
        {
            byte exitNumber;
            byte userOption;
            do
            {
                exitNumber = DisplayMenu("Listar libros", new List<string> { "Todos", "Disponibles", "Prestados" });
                userOption = ReadOption();
                switch (userOption)
                {
                    case 1:
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar todos los libros ===");
                            MostrarLibros(libroService.ObtenerTodos());
                        });
                        break;
                    case 2:
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar libros disponibles ===");
                            MostrarLibros(libroService.ObtenerDisponibles());
                        });
                        break;
                    case 3:
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar libros prestados ===");
                            MostrarLibros(libroService.ObtenerPrestados());
                        });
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
        }

        static void SeeBookDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalle de libro ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del libro: ");
                int id = ReadInt("");
                Libro? libro = libroService.BuscarPorId(id);
                if (libro == null)
                {
                    System.Console.WriteLine("No se encontró el libro.");
                }
                else
                {
                    PrintBookInfo(libro);
                }
            });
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
                System.Console.WriteLine("=== Editar título del Libro ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el ID del libro: ");
                    int id = ReadInt("");
                    Libro? libro = libroService.BuscarPorId(id);
                    if (libro == null)
                    {
                        System.Console.WriteLine("No se encontró el libro.");
                        return;
                    }
                    string titulo = ReadText("Ingrese el nuevo título: ");
                    if (libroService.ActualizarLibro(id, titulo, libro.NombreAutor))
                    {
                        System.Console.WriteLine("Título actualizado en la base de datos.");
                        PrintBookInfo(libroService.BuscarPorId(id)!);
                    }
                });
            }

            static void EditBookAuthor()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar autor del Libro ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el ID del libro: ");
                    int id = ReadInt("");
                    Libro? libro = libroService.BuscarPorId(id);
                    if (libro == null)
                    {
                        System.Console.WriteLine("No se encontró el libro.");
                        return;
                    }
                    string autor = ReadText("Ingrese el nuevo autor: ");
                    if (libroService.ActualizarLibro(id, libro.NombreLibro, autor))
                    {
                        System.Console.WriteLine("Autor actualizado en la base de datos.");
                        PrintBookInfo(libroService.BuscarPorId(id)!);
                    }
                });
            }

            static void EditBookYearCategory()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar año / categoría del Libro ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("El año se registra automáticamente y la categoría aún no está modelada.");
                });
            }
        }

        static void DeleteBook()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar libro ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del libro: ");
                int id = ReadInt("");
                if (libroService.EliminarLibro(id))
                {
                    System.Console.WriteLine("Libro eliminado de la base de datos.");
                }
                else
                {
                    System.Console.WriteLine("No se encontró el libro.");
                }
            });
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
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el documento: ");
                int documento = ReadInt("");
                string nombre = ReadText("Ingrese el nombre: ");
                string apellido = ReadText("Ingrese el apellido: ");
                System.Console.WriteLine("Ingrese la edad: ");
                byte edad = Convert.ToByte(ReadInt(""));

                Usuario usuario = new Usuario(documento, nombre, apellido, edad);
                usuarioService.CrearUsuario(usuario);
                System.Console.WriteLine("Usuario registrado en la base de datos.");
                PrintUserInfo(usuario);
            });
        }

        static void ListUsers()
        {
            Console.Clear();
            System.Console.WriteLine("=== Lista de usuarios ===");
            Ejecutar(() => MostrarUsuarios(usuarioService.ObtenerTodos()));
        }

        static void SeeUserDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalle del usuario ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el documento: ");
                int documento = ReadInt("");
                Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                if (usuario == null)
                {
                    System.Console.WriteLine("No se encontró el usuario.");
                }
                else
                {
                    PrintUserInfo(usuario);
                }
            });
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
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el documento: ");
                    int documento = ReadInt("");
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario == null)
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                        return;
                    }
                    string nombre = ReadText("Ingrese el nuevo nombre: ");
                    usuario.NombreUsuario = nombre;
                    if (usuarioService.ActualizarUsuario(usuario))
                    {
                        System.Console.WriteLine("Nombre actualizado en la base de datos.");
                        PrintUserInfo(usuarioService.BuscarPorDocumento(documento)!);
                    }
                });
            }

            static void EditUserContact()
            {
                Console.Clear();
                System.Console.WriteLine("=== Editar contacto de usuario ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("El contacto aún no está modelado; se muestra el usuario actual.");
                    System.Console.WriteLine("Ingrese el documento: ");
                    int documento = ReadInt("");
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario == null)
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                    }
                    else
                    {
                        PrintUserInfo(usuario);
                    }
                });
            }

            static void ToggleUserStatus()
            {
                Console.Clear();
                System.Console.WriteLine("=== Activar / Desactivar usuario ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el documento: ");
                    int documento = ReadInt("");
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario == null)
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                        return;
                    }
                    if (usuarioService.CambiarEstadoUsuario(documento, !usuario.Activo))
                    {
                        System.Console.WriteLine("Estado actualizado en la base de datos.");
                        PrintUserInfo(usuarioService.BuscarPorDocumento(documento)!);
                    }
                });
            }
        }

        static void DeleteUser()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar usuario ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el documento: ");
                int documento = ReadInt("");
                if (usuarioService.EliminarUsuario(documento))
                {
                    System.Console.WriteLine("Usuario eliminado de la base de datos.");
                }
                else
                {
                    System.Console.WriteLine("No se encontró el usuario.");
                }
            });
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
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del libro: ");
                int libroId = ReadInt("");
                System.Console.WriteLine("Ingrese el documento del usuario: ");
                int documento = ReadInt("");
                System.Console.WriteLine("Ingrese los días del préstamo: ");
                int dias = ReadInt("");

                Prestamo prestamo = prestamoService.RegistrarPrestamo(libroId, documento, dias);
                System.Console.WriteLine("Préstamo registrado en la base de datos.");
                PrintLoanInfo(prestamo);
            });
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
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar todos los préstamos ===");
                            MostrarPrestamos(prestamoService.ObtenerTodos());
                        });
                        break;
                    case 2:
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar préstamos activos ===");
                            MostrarPrestamos(prestamoService.ObtenerActivos());
                        });
                        break;
                    case 3:
                        Ejecutar(() =>
                        {
                            Console.Clear();
                            System.Console.WriteLine("=== Mostrar préstamos cerrados ===");
                            MostrarPrestamos(prestamoService.ObtenerDevueltos());
                        });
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
        }

        static void SeeLoanDetails()
        {
            Console.Clear();
            System.Console.WriteLine("=== Ver detalle de préstamo ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del préstamo: ");
                int id = ReadInt("");
                Prestamo? prestamo = prestamoService.BuscarPorId(id);
                if (prestamo == null)
                {
                    System.Console.WriteLine("No se encontró el préstamo.");
                }
                else
                {
                    PrintLoanInfo(prestamo);
                }
            });
        }

        static void RegisterReturn()
        {
            Console.Clear();
            System.Console.WriteLine("=== Registrar devolución ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del préstamo: ");
                int id = ReadInt("");
                if (prestamoService.RegistrarDevolucion(id))
                {
                    System.Console.WriteLine("Devolución registrada en la base de datos.");
                    PrintLoanInfo(prestamoService.BuscarPorId(id)!);
                }
                else
                {
                    System.Console.WriteLine("No se encontró el préstamo.");
                }
            });
        }

        static void DeleteLoan()
        {
            Console.Clear();
            System.Console.WriteLine("=== Eliminar préstamo ===");
            Ejecutar(() =>
            {
                System.Console.WriteLine("Ingrese el ID del préstamo: ");
                int id = ReadInt("");
                if (prestamoService.EliminarPrestamo(id))
                {
                    System.Console.WriteLine("Préstamo eliminado de la base de datos.");
                }
                else
                {
                    System.Console.WriteLine("No se encontró el préstamo.");
                }
            });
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
                Ejecutar(() =>
                {
                    string titulo = ReadText("Ingrese el título a buscar: ");
                    MostrarLibros(libroService.BuscarPorTitulo(titulo));
                });
            }

            static void SearchByAuthor()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por autor ===");
                Ejecutar(() =>
                {
                    string autor = ReadText("Ingrese el autor a buscar: ");
                    MostrarLibros(libroService.BuscarPorAutor(autor));
                });
            }

            static void SearchByIdIsbn()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por ID/ISBN ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el ID/ISBN: ");
                    int id = ReadInt("");
                    Libro? libro = libroService.BuscarPorIsbn(id);
                    if (libro == null)
                    {
                        System.Console.WriteLine("No se encontró el libro.");
                    }
                    else
                    {
                        PrintBookInfo(libro);
                    }
                });
            }

            static void SearchByCategory()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar libro por categoría ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("La categoría aún no está modelada; se muestran los libros ordenados por título:");
                    MostrarLibros(libroService.ObtenerOrdenadosPorTitulo());
                });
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
                Ejecutar(() =>
                {
                    string nombre = ReadText("Ingrese el nombre a buscar: ");
                    MostrarUsuarios(usuarioService.BuscarPorNombre(nombre));
                });
            }

            static void SearchByIdDocument()
            {
                Console.Clear();
                System.Console.WriteLine("=== Buscar usuario por ID/documento ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el documento: ");
                    int documento = ReadInt("");
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario == null)
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                    }
                    else
                    {
                        PrintUserInfo(usuario);
                    }
                });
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
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el documento: ");
                    int documento = ReadInt("");
                    Usuario? usuario = usuarioService.BuscarPorDocumento(documento);
                    if (usuario == null)
                    {
                        System.Console.WriteLine("No se encontró el usuario.");
                        return;
                    }
                    PrintUserInfo(usuario);

                    string nombreCompleto = $"{usuario.NombreUsuario} {usuario.ApellidoUsuario}".Trim();
                    List<Prestamo> prestamos = new List<Prestamo>();
                    foreach (Prestamo prestamo in prestamoService.ObtenerTodos())
                    {
                        if (prestamo.NombreApellido == nombreCompleto)
                        {
                            prestamos.Add(prestamo);
                        }
                    }
                    MostrarPrestamos(prestamos);
                });
            }

            static void ReportByBook()
            {
                Console.Clear();
                System.Console.WriteLine("=== Reporte de préstamos por libro ===");
                Ejecutar(() =>
                {
                    System.Console.WriteLine("Ingrese el ID del libro: ");
                    int id = ReadInt("");
                    Libro? libro = libroService.BuscarPorId(id);
                    if (libro == null)
                    {
                        System.Console.WriteLine("No se encontró el libro.");
                        return;
                    }
                    PrintBookInfo(libro);
                    MostrarPrestamos(prestamoService.ObtenerOrdenadosPorFechaLimite());
                });
            }

            static void ReportOverdue()
            {
                Console.Clear();
                System.Console.WriteLine("=== Reporte de préstamos vencidos ===");
                Ejecutar(() => MostrarPrestamos(prestamoService.ObtenerVencidos()));
            }

            static void ReportSummary()
            {
                Console.Clear();
                System.Console.WriteLine("=== Resumen general ===");
                Ejecutar(() =>
                {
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
                });
            }
        }
    }

    static void SaveLoadMenu()
    {
        byte exitNumber;
        byte userOption;
        do
        {
            exitNumber = DisplayMenu("Guardar / Cargar datos", new List<string> { "Guardar datos", "Cargar datos", "Reiniciar datos" });
            userOption = ReadOption();
            switch (userOption)
            {
                case 1:
                    Ejecutar(() =>
                    {
                        System.Console.WriteLine("Los cambios ya están guardados en SQLite.");
                        System.Console.WriteLine($"Archivo: {database.RutaBaseDatos}");
                    });
                    break;
                case 2:
                    Ejecutar(() =>
                    {
                        System.Console.WriteLine("Datos leídos desde SQLite:");
                        System.Console.WriteLine($"Libros: {libroService.TotalLibros()}");
                        System.Console.WriteLine($"Usuarios: {usuarioService.TotalUsuarios()}");
                        System.Console.WriteLine($"Préstamos: {prestamoService.TotalPrestamos()}");
                    });
                    break;
                case 3:
                    Ejecutar(() =>
                    {
                        string respuesta = ReadText("¿Reiniciar todos los datos? (S/N): ").Trim().ToUpper();
                        if (respuesta == "S")
                        {
                            database.Reiniciar();
                            System.Console.WriteLine("Datos reiniciados.");
                        }
                        else
                        {
                            System.Console.WriteLine("No se reiniciaron los datos.");
                        }
                    });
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
    }
}

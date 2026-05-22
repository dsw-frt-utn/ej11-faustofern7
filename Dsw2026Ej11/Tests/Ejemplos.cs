using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        CasoList casoList = new CasoList();

        Alumno alumno1 = new Alumno(1, "Fausto", 8.5);
        Alumno alumno2 = new Alumno(2, "Martin", 7.8);
        Alumno alumno3 = new Alumno(3, "Lucas", 9.2);

        casoList.AgregarAlumno(alumno1);
        casoList.AgregarAlumno(alumno2);
        casoList.AgregarAlumno(alumno3);

        Console.WriteLine("LISTA DE ALUMNOS:");

        foreach (Alumno alumno in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alumno.Nombre);
        }

        Console.WriteLine("\nBUSCAR ALUMNO EXISTENTE:");

        Alumno? alumnoEncontrado = casoList.BuscarAlumnoPorNombre("Martin");

        if (alumnoEncontrado != null)
        {
            Console.WriteLine(alumnoEncontrado.Nombre);
        }

        Console.WriteLine("\nBUSCAR ALUMNO INEXISTENTE:");

        Alumno? alumnoNoExiste = casoList.BuscarAlumnoPorNombre("Pedro");

        if (alumnoNoExiste == null)
        {
            Console.WriteLine("No existe");
        }

        Console.WriteLine("\nELIMINAR UN ALUMNO:");

        casoList.EliminarAlumno(alumno2);

        foreach (Alumno alumno in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alumno.Nombre);
        }

        Console.WriteLine("\nELIMINAR PRIMER ELEMENTO:");

        casoList.EliminarAlumnoEnPosicion(0);

        foreach (Alumno alumno in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(alumno.Nombre);
        }
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        CasoDictionary casoDictionary = new CasoDictionary();

        Alumno alumno1 = new Alumno(1, "Fausto", 8.5);
        Alumno alumno2 = new Alumno(2, "Martin", 7.8);
        Alumno alumno3 = new Alumno(3, "Lucas", 9.2);

        casoDictionary.AgregarAlumno(100, alumno1);
        casoDictionary.AgregarAlumno(101, alumno2);
        casoDictionary.AgregarAlumno(102, alumno3);

        Console.WriteLine("LISTA DE ALUMNOS:");

        foreach (var alumno in casoDictionary.ObtenerAlumnos())
        {
            Console.WriteLine($"{alumno.Key} - {alumno.Value.Nombre}");
        }

        Console.WriteLine("\nBUSCAR POR CLAVE:");

        Alumno? alumnoEncontrado = casoDictionary.BuscarAlumnoPorLegajo(101);

        if (alumnoEncontrado != null)
        {
            Console.WriteLine(alumnoEncontrado.Nombre);
        }

        Console.WriteLine("\nBUSCAR CLAVE INEXISTENTE:");

        Alumno? alumnoNoExiste = casoDictionary.BuscarAlumnoPorLegajo(999);

        if (alumnoNoExiste == null)
        {
            Console.WriteLine("No existe");
        }

        Console.WriteLine("\nELIMINAR ALUMNO:");

        casoDictionary.EliminarAlumnoPorLegajo(101);

        foreach (var alumno in casoDictionary.ObtenerAlumnos())
        {
            Console.WriteLine($"{alumno.Key} - {alumno.Value.Nombre}");
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        CasoLinq casoLinq = new CasoLinq();

        casoLinq.AgregarLibro(new Libro(10, "C#", 15000));
        casoLinq.AgregarLibro(new Libro(20, "Java", 25000));
        casoLinq.AgregarLibro(new Libro(30, "Python", 18000));

        Console.WriteLine("PRIMER LIBRO:");
        Console.WriteLine(casoLinq.GetPrimero()?.Titulo);

        Console.WriteLine("\nULTIMO LIBRO:");
        Console.WriteLine(casoLinq.GetUltimo()?.Titulo);

        Console.WriteLine("\nTOTAL PRECIOS:");
        Console.WriteLine(casoLinq.GetTotalPrecios());

        Console.WriteLine("\nPROMEDIO PRECIOS:");
        Console.WriteLine(casoLinq.GetPromedioPrecios());

        Console.WriteLine("\nLIBROS ID > 15:");

        foreach (Libro libro in casoLinq.GetListById())
        {
            Console.WriteLine(libro.Titulo);
        }

        Console.WriteLine("\nLIBROS FORMATEADOS:");

        foreach (string libro in casoLinq.GetLibros())
        {
            Console.WriteLine(libro);
        }

        Console.WriteLine("\nLIBRO MAYOR PRECIO:");
        Console.WriteLine(casoLinq.GetMayorPrecio()?.Titulo);

        Console.WriteLine("\nLIBRO MENOR PRECIO:");
        Console.WriteLine(casoLinq.GetMenorPrecio()?.Titulo);

        Console.WriteLine("\nLIBROS MAYOR AL PROMEDIO:");

        foreach (Libro libro in casoLinq.GetMayorPromedio())
        {
            Console.WriteLine(libro.Titulo);
        }

        Console.WriteLine("\nLIBROS ORDENADOS DESC:");

        foreach (Libro libro in casoLinq.GetLibrosOrdenadosTituloDesc())
        {
            Console.WriteLine(libro.Titulo);
        }
    }
}
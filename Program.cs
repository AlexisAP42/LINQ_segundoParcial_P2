


/*


using System;
using System.Collections.Generic;
using System.Linq;



class Program
{
    static void Main()
    {
        // 1. Definir una lista de números
        List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        // 2. Consulta LINQ para obtener números pares
        var numerosPares = from numero in numeros
                           where numero % 2 == 0
                           select numero;

        // 3. Mostrar resultados
        Console.WriteLine("Números Pares:");
        foreach (var numero in numerosPares)
        {
            Console.WriteLine(numero);
        }
        
    } 
}


*/













/*


using System;
using System.Collections.Generic;
using System.Linq;

namespace GestionEscolar
{
    // 1. DEFINICIÓN DE LA CLASE
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
    }

    // 2. CLASE PRINCIPAL
    class Program
    {
        static void Main(string[] args)
        {
            // --- A. CREACIÓN DE DATOS ---
            List<Estudiante> estudiantes = new List<Estudiante>
            {
                new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
                new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
                new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
                new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 }
            };

            // --- B. CONSULTAS LINQ ---

            // Consulta 1: Filtrar mayores de 20 años
            var estudiantesMayoresDe20 = from estudiante in estudiantes
                                         where estudiante.Edad > 20
                                         select estudiante;

            Console.WriteLine("--- Estudiantes Mayores de 20 Años ---");
            foreach (var estudiante in estudiantesMayoresDe20)
            {
                Console.WriteLine($"Nombre: {estudiante.Nombre}, Edad: {estudiante.Edad}");
            }

            // Consulta 2: Ordenar por nombre (alfabéticamente)
            var estudiantesOrdenados = from estudiante in estudiantes
                                       orderby estudiante.Nombre
                                       select estudiante;

            Console.WriteLine("\n--- Estudiantes Ordenados por Nombre ---");
            foreach (var estudiante in estudiantesOrdenados)
            {
                Console.WriteLine(estudiante.Nombre);
            }

            // Consulta 3: Proyección (Seleccionar solo el nombre)
            var nombresEstudiantes = from estudiante in estudiantes
                                     select estudiante.Nombre;

            Console.WriteLine("\n--- Solo Nombres (Lista Simple) ---");
            foreach (var nombre in nombresEstudiantes)
            {
                Console.WriteLine(nombre);
            }
            
            // Evita que la consola se cierre inmediatamente (opcional)
            Console.ReadLine(); 
        }
    }
}


*/



using System;
using System.Linq;
using GestionEscolar;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Conectando a SQL Server...");

        using (var context = new EscuelaContext())
        {
            // Esto intentará conectarse. Si falla, nos dará un error claro.
            if (context.Database.CanConnect())
            {
                Console.WriteLine("¡Conexión Exitosa!");

                var lista = context.Estudiantes.ToList();
                Console.WriteLine($"Se encontraron {lista.Count} estudiantes:");

                foreach (var est in lista)
                {
                    Console.WriteLine($" - {est.Nombre} ({est.Edad} años)");
                }
            }
            else
            {
                Console.WriteLine("No se pudo conectar a la base de datos.");
            }
        }
    }
}

























































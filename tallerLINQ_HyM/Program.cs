using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static tallerLINQ_HyM.Program;

namespace tallerLINQ_HyM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Definir una lista de números
            List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // Consulta LINQ para obtener números pares
            var numerosPares = from numero in numeros
                               where numero % 2 == 0
                               select numero;
            // Mostrar resultados
            Console.WriteLine("Números Pares:");
            foreach (var numero in numerosPares)
            {
                Console.WriteLine(numero);
            }

            Console.ReadKey();

            List<Estudiante> estudiantes = new List<Estudiante>
{
    new Estudiante { Id = 1, Nombre = "Ana", Edad = 20 },
    new Estudiante { Id = 2, Nombre = "Carlos", Edad = 22 },
    new Estudiante { Id = 3, Nombre = "Juan", Edad = 19 },
    new Estudiante { Id = 4, Nombre = "Maria", Edad = 21 },
    new Estudiante { Id = 5, Nombre = "Pedro", Edad = 19 }
};



            // Consulta LINQ para proyectar solo los nombres de los estudiantes
            var nombresEstudiantes = from estudiante in estudiantes
                                     select estudiante.Nombre;
            Console.WriteLine("\nNombres de los Estudiantes:");
            foreach (var nombre in nombresEstudiantes)
            {
                Console.WriteLine(nombre);
            }



            Console.ReadKey();

            // Estudiantes con edad entre 20 y 22
            var rangoEdad = estudiantes
                .Where(e => e.Edad >= 20 && e.Edad <= 22)
                .ToList();

            Console.WriteLine("\nEstudiantes con edad entre 20 y 22:");
            foreach (var est in rangoEdad)
            {
                Console.WriteLine($"{est.Nombre} - {est.Edad}");
            }

            Console.ReadKey();

            // Estuantes en orden descendente
            var ordenDesc = estudiantes
                .OrderByDescending(e => e.Nombre)
                .ToList();

            Console.WriteLine("\nEstudiantes ordenados por nombre (descendente):");
            foreach (var est in ordenDesc)
            {
                Console.WriteLine(est.Nombre);
            }

          

            Console.ReadKey();

            // Cuántos estudiantes tienen 21 años
            var contar21 = estudiantes
                .Count(e => e.Edad == 21);

            Console.WriteLine($"\nCantidad de estudiantes con 21 años: {contar21}");

            Console.ReadKey();

            // Ver si hay un estudiante llamado 'Pedro'
            var existePedro = estudiantes
                .Any(e => e.Nombre == "Pedro");

            Console.WriteLine($"\n¿Existe un estudiante llamado Pedro?: {existePedro}");

            Console.ReadKey();

            // Contar cuántos tienen edad >= 21
            var cantidad21omas = (from e in estudiantes
                                  where e.Edad >= 21
                                  select e).Count();

            Console.WriteLine("\nCantidad de estudiantes con edad >= 21:");
            Console.WriteLine(cantidad21omas);


            Console.ReadKey();

            // Por edad
            var agrupadosPorEdad = from e in estudiantes
                                   group e by e.Edad into grupo
                                   select new
                                   {
                                       Edad = grupo.Key,
                                       Estudiantes = grupo.ToList()
                                   };

            Console.WriteLine("\nEstudiantes agrupados por edad:");
            foreach (var grupo in agrupadosPorEdad)
            {
                Console.WriteLine($"\nEdad: {grupo.Edad}");

                foreach (var est in grupo.Estudiantes)
                {
                    Console.WriteLine($" - {est.Nombre}");
                }
            }

            Console.ReadKey();

            // Configurar la conexión a la base de datos
            string connectionString = @"Data Source=.;Initial Catalog=EscuelaDB;Integrated Security=True";
            DataContext db = new DataContext(connectionString);

            // Consulta LINQ to SQL para obtener estudiantes mayores de 20 años
            var estudiantesMayoresDe20 = from estudiante in db.GetTable<Estudiante>()
                                         where estudiante.Edad > 20
                                         select estudiante;

            Console.WriteLine("\nEstudiantes Mayores de 20 Años (En la base de datos):");
            foreach (var estudiante in estudiantesMayoresDe20)
            {
                Console.WriteLine(estudiante.Nombre);
            }

        }
    }
}


   
  
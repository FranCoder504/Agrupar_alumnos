using System;
using System.Collections.Generic;
using System.Linq;

public class Alumno
{
    public string Nombre { get; set; }
    public string Curso { get; set; }
}

public class Program
{
    public static void Main()
    {
        var alumnos = new List<Alumno>
        {
            new Alumno { Nombre = "Ana", Curso = "Matemáticas" },
            new Alumno { Nombre = "Luis", Curso = "Historia" },
            new Alumno { Nombre = "Carlos", Curso = "Matemáticas" },
            new Alumno { Nombre = "María", Curso = "Historia" },
            new Alumno { Nombre = "Diego", Curso = "Matemáticas" }
        };

        var agrupados = alumnos.GroupBy(a => a.Curso);

        foreach (var grupo in agrupados)
        {
            Console.WriteLine($"Curso: {grupo.Key}");
            foreach (var alumno in grupo)
            {
                Console.WriteLine($"  - {alumno.Nombre}");
            }
        }
    }
}

using System;
using System.Linq;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

public record Empleado(string Nombre, string Cargo, string Titulo, int Antiguedad, bool EsPlanta);
public record Relacion(string PersonaA, string PersonaB, string Vinculo);

class Program
{
    static void Main()
    {
        string connectionString =
            "Server=tcp:xxx;" +
            "Initial Catalog=xxx;" +
            "User ID=xxx;" +
            "Password=xxxx;" +
            "Encrypt=True;";

        using var connection = new SqlConnection(connectionString);
        connection.Open();

        var empleados = connection.Query<Empleado>("SELECT * FROM Empleados").ToList();
        var relaciones = connection.Query<Relacion>("SELECT * FROM Relaciones").ToList();

        Console.WriteLine("☁️ Datos cargados desde Azure SQL\n");

        var bono = empleados
            .Where(e => e.Cargo == "Profesor" && e.Titulo == "Magister" && e.EsPlanta)
            .Select(e => new { e.Nombre, Bono = 0.15 });

        Console.WriteLine("📌 Bono:");
        foreach (var b in bono)
            Console.WriteLine($"{b.Nombre} → {b.Bono * 100}%");

        var prima = empleados
            .Where(e => e.Cargo == "Sistemas" || e.Antiguedad > 3)
            .Select(e => e.Nombre);

        Console.WriteLine("\n📌 Prima extra:");
        foreach (var p in prima)
            Console.WriteLine($"{p}");

        var nepotismo =
            from e1 in empleados
            from e2 in empleados
            from r in relaciones
            where r.Vinculo == "Hermano"
                && r.PersonaA == e1.Nombre
                && r.PersonaB == e2.Nombre
            select new { Persona1 = e1.Nombre, Persona2 = e2.Nombre };

        Console.WriteLine("\n📌 Nepotismo:");
        foreach (var n in nepotismo)
            Console.WriteLine($"{n.Persona1} conflicto con {n.Persona2}");

        var tios =
            from r1 in relaciones
            where r1.Vinculo == "Hermano"
            join r2 in relaciones
                on r1.PersonaB equals r2.PersonaA
            where r2.Vinculo == "Padre"
            select new
            {
                Tio = r1.PersonaA,
                Sobrino = r2.PersonaB
            };

        Console.WriteLine("\n📌 Tíos:");
        foreach (var t in tios)
            Console.WriteLine($"{t.Tio} es tío de {t.Sobrino}");
    }
}



//using System;
//using System.Collections.Generic;
//using System.Linq;
//
//public record Empleado(string Nombre, string Cargo, string Titulo, int Antiguedad, bool EsPlanta);
//
//public record Relacion(string PersonaA, string PersonaB, string Vinculo);
//
//class Program
//{
//    static void Main()
//    {
//        // =========================
//        // 📌 BASE DE HECHOS (LPO)
//        // =========================
//
//        var empleados = new List<Empleado>
//        {
//            new Empleado("Carlos Mujica", "Profesor", "Magister", 10, true),
//            new Empleado("Gustavo Mujica", "Urologo", "Especialista", 5, false),
//            new Empleado("Luis Mujica", "Oftalmologo", "Especialista", 6, false),
//            new Empleado("Luciana Mujica", "Sistemas", "Ingeniera", 4, false),
//            new Empleado("Helena Mujica", "RRHH", "Tecnico", 2, false)
//        };
//
//        var relaciones = new List<Relacion>
//        {
//            new Relacion("Gustavo Mujica", "Luis Mujica", "Hermano"),
//            new Relacion("Carlos Mujica", "Gustavo Mujica", "Hermano"),
//            new Relacion("Gustavo Mujica", "Luciana Mujica", "Padre")
//        };
//
//        // =========================
//        // 📌 A. REGLA BONO DOCENTE
//        // =========================
//
//        var bonoDocentes = empleados
//            .Where(e => e.Cargo == "Profesor"
//                     && e.Titulo == "Magister"
//                     && e.EsPlanta)
//            .Select(e => new { e.Nombre, Bono = 0.15 });
//
//        Console.WriteLine("📌 Bono docentes:");
//        foreach (var b in bonoDocentes)
//            Console.WriteLine($"{b.Nombre} → {b.Bono * 100}%");
//
//        // =========================
//        // 📌 B. PRIMA EXTRA
//        // =========================
//
//        var primaExtra = empleados
//            .Where(e => e.Cargo == "Sistemas" || e.Antiguedad > 3)
//            .Select(e => new { e.Nombre, Prima = true });
//
//        Console.WriteLine("\n📌 Prima extra:");
//        foreach (var p in primaExtra)
//            Console.WriteLine($"{p.Nombre} recibe prima");
//
//        // =========================
//        // 📌 C. NEPOTISMO (RESTRICCIÓN)
//        // =========================
//
//        var nepotismo =
//            from e1 in empleados
//            from e2 in empleados
//            from r in relaciones
//            where r.Vinculo == "Hermano"
//               && r.PersonaA == e1.Nombre
//               && r.PersonaB == e2.Nombre
//            select new
//            {
//                Persona1 = e1.Nombre,
//                Persona2 = e2.Nombre
//            };
//
//            Console.WriteLine("\n📌 Nepotismo detectado:");
//            foreach (var n in nepotismo)
//                Console.WriteLine($"{n.Persona1} tiene conflicto familiar con {n.Persona2}");
//
//        // =========================
//        // 📌 D. TÍO (INFERENCIA LÓGICA)
//        // =========================
//
//        var tios = from r1 in relaciones
//                   where r1.Vinculo == "Hermano"
//                   join r2 in relaciones
//                   on r1.PersonaB equals r2.PersonaA
//                   where r2.Vinculo == "Padre"
//                   select new
//                   {
//                       Tio = r1.PersonaA,
//                       Sobrino = r2.PersonaB
//                   };
//
//        Console.WriteLine("\n📌 Relaciones de tío:");
//        foreach (var t in tios)
//            Console.WriteLine($"{t.Tio} es tío de {t.Sobrino}");
//    }
//}
//
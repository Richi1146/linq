
using Sprint2.Controllers;

class Program
{
  static void Main()
  {
    // // Ejemplo: Consultar usuarios en la base de datos
    // UserController userController = new UserController();
    // foreach (var user in userController.Index())
    // {
    //   Console.WriteLine($"{user.Id} - {user.Name} - {user.Email}");
    // }
    //
    // // Ejemplo 1: LINQ con listas
    // List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6 };
    // // Sintaxis de consulta LINQ
    // var pares = from n in numeros
    //       where n % 2 == 0
    //       select n;
    // // Sintaxis de métodos LINQ
    // var pares2 = numeros.Where(n => n % 2 == 0);
    // Console.WriteLine("Números pares:");
    // foreach (var n in pares2)
    // {
    //   Console.WriteLine(n);
    // }
    //
    // // Ejemplo 2: LINQ con arrays
    // string[] palabras = { "arbol", "casa", "auto", "sol", "avion" };
    // var palabrasConA = palabras.Where(p => p.StartsWith("a"));
    // Console.WriteLine("Palabras que empiezan por 'a':");
    // foreach (var p in palabrasConA)
    // {
    //   Console.WriteLine(p);
    // }
    //
    // // Ejemplo 3: LINQ con diccionarios
    // Dictionary<string, int> productos = new Dictionary<string, int>
    // {
    //   { "Manzana", 30 },
    //   { "Banana", 60 },
    //   { "Naranja", 80 },
    //   { "Pera", 40 }
    // };
    // var productosCaros = from prod in productos
    //            where prod.Value > 50
    //            select prod;
    // Console.WriteLine("Productos con valor mayor a 50:");
    // foreach (var prod in productosCaros)
    // {
    //   Console.WriteLine($"{prod.Key}: {prod.Value}");
    // }

    // Ejemplo 4: LINQ con Entity Framework Core (base de datos)
    using (var db = new Sprint2.Data.MysqlDbContext())
    {
      // Usuarios con email de Gmail
      var usuariosGmail = from u in db.users
                where u.Email.Contains("gmail")
                select u;
      Console.WriteLine("Usuarios con email de Gmail:");
      foreach (var u in usuariosGmail)
      {
        Console.WriteLine($"{u.Name} - {u.Email}");
      }
    
      // Contar usuarios cuyo nombre empieza por 'A'
      var cantidad = db.users.Count(u => u.Name.StartsWith("A"));
      Console.WriteLine($"Cantidad de usuarios cuyo nombre empieza por 'A': {cantidad}");
    
      // Proyección: obtener solo nombres y correos
      var datos = db.users.Select(u => new { u.Name, u.Email });
      Console.WriteLine("Nombres y correos de usuarios:");
      foreach (var d in datos)
      {
        Console.WriteLine($"{d.Name} - {d.Email}");
      }
    }
  }
}


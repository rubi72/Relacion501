namespace Relacion501;

class Program
{
  static void Main(string[] args)
  {
    Console.Clear();
    var receta1 = new Receta(3, "el papu pro", ["papas", "huevos", "filete", "arroz"]);
    var receta2 = new Receta(3, "el noob", ["pene rico", "macarrones"]);

    Console.WriteLine(receta1);
    Console.WriteLine(receta2);
  }
}

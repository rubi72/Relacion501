namespace Relacion501;

class Program
{
  static void Main(string[] args)
  {
    Console.Clear();

    Receta[] recetas = new Receta[]
  {
    new Receta(1, "Pasta", Dificultad.Intermedio,
              ["Harina", "Huevos", "Tomate"], 25),

    new Receta("Ensalada"),

    new Receta(7, "Pizza", 60),

    new Receta("Sopa", ["Agua", "Verduras"], 15)
  };

    for (int i = 0; i < recetas.Length; i++)
    {
      Console.WriteLine(recetas[i]);
    }

    Console.WriteLine();
    Console.WriteLine("--JSON--");
    Console.WriteLine();

    for (int i = 0; i < recetas.Length; i++)
    {
      Console.WriteLine(recetas[i].ToJson());
    }
  }
}

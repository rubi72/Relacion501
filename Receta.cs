using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using System.Xml.Serialization;
using Newtonsoft.Json;


public enum Categoria { Desayuno, Almuerzo, Cena, Postre }
public enum Dificultad { Facil, Intermedio, Dificil }

public class Receta
{

  private static int contadorID = 0;
  private const string errorNombre = "El nombre no puede estar vacío o ser nulo.";


  private string? _nombre; // -> Campo
  private int _id;

  public int Id
  {
    get => _id;
    init
    {
      if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "El Id debe ser >= 0 o superior al anterior");
      _id = value;

      if (value > contadorID)
      {
        contadorID = value;
      }
    }
  }
  public string? Nombre
  {
    get => _nombre;
    set
    {
      if (string.IsNullOrWhiteSpace(value))
        throw new ArgumentException(errorNombre);
      //else
      _nombre = value;
    }
  }
  public string[] Ingredientes { get; set; }       // Propiedad autoimplementada de ARRAY VACIO
  public int? TiempoPreparacion { get; set; }      // Propiedad autoimplementada 
  public Categoria? Categoria { get; set; }        // Propiedad autoimplementada inmutable
  public Dificultad Dificultad { get; init; }      // Propiedad autoimplementada inmutable
  public DateTime FechaCreacion { get; }           // Propiedad autoimplementada inmutable 

  public string ResumenIngredientes =>
      Ingredientes?.Length > 0 ? string.Join(", ", Ingredientes) : "Sin ingredientes";
  public bool EsRapida => TiempoPreparacion <= 30;
  public override string ToString()
  {
    string resultado = $"\nID: {Id}\nNombre: {Nombre}\nIngredientes: {ResumenIngredientes}";

    if (TiempoPreparacion.HasValue)
      resultado += $"\nTiempo de Preparación: {TiempoPreparacion} min";

    resultado += $"\nDificultad: {Dificultad}";

    resultado += $"\nEs rápida: {(EsRapida ? "Sí" : "No")}";

    return resultado;
    // \n{FechaCreacion:d} {FechaCreacion:T}
  }

  // Constructor 
  public Receta(int id, string nombre, Dificultad _Dificultad, string[]? ingredientes = null, int? tiempoPreparacion = null)
  {
    Id = id;
    Nombre = nombre;
    Ingredientes = ingredientes ?? [];
    TiempoPreparacion = tiempoPreparacion;
    Dificultad = _Dificultad;
    FechaCreacion = DateTime.Now;                // Coge la fecha del sistema para crear la recete
  }
  public Receta(string nombre, string[]? ingredientes = null, int? tiempoPreparacion = null)
  {
    Id = ++contadorID;
    Nombre = nombre;
    Ingredientes = ingredientes ?? [];
    TiempoPreparacion = tiempoPreparacion;
    FechaCreacion = DateTime.Now;
  }
  public Receta(int id, string nombre, int tiempoPreparacion)
  {
    Id = id;
    Nombre = nombre;
    Ingredientes = [];
    TiempoPreparacion = tiempoPreparacion;
    FechaCreacion = DateTime.Now;
  }
  public string ToJson()
  {
    return JsonConvert.SerializeObject(this, Formatting.Indented);
  }

}
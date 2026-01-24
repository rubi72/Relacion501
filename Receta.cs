public enum Categoria { Desayuno, Almuerzo, Cena, Postre }
public enum Dificultad { Facil, Intermedio, Dificil }

public class Receta
{
  private const string errorNombre = "El nombre no puede estar vacío o ser nulo.";
    private string? _nombre; // -> Campo
    private int _id;
    public int Id {
    get => _id;
    init
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "El Id debe ser >= 0");
        _id = value;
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
    public string[] Ingredientes { get; set; } // Propiedad autoimplementada de ARRAY VACIO
    public int? TiempoPreparacion { get; set; }      // Propiedad autoimplementada 
    public Categoria? Categoria { get; set; }        // Propiedad autoimplementada inmutable
    public Dificultad Dificultad { get; init; }      // Propiedad autoimplementada inmutable
    public DateTime FechaCreacion { get; }           // Propiedad autoimplementada inmutable 

    public string ResumenIngredientes => 
        Ingredientes?.Length > 0 ? string.Join(", ", Ingredientes) : "Sin ingredientes";

  public override string ToString()
  {
    return $"\nNombre: {Nombre} \nIngredientes: {ResumenIngredientes} \n \n";
  // \n{FechaCreacion:d} {FechaCreacion:T}
  }

    // Constructor 
    public Receta(int id, string nombre, string[]? ingredientes = null ,int? tiempoPreparacion = null)
    {
        Id = id;
        Nombre = nombre;
        Ingredientes = ingredientes ?? [];
        TiempoPreparacion = tiempoPreparacion;
        FechaCreacion = DateTime.Now;                // Coge la fecha del sistema para crear la recete
    }
}
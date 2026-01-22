public enum Categoria { Desayuno, Almuerzo, Cena, Postre }
public enum Dificultad { Facil, Intermedio, Dificil }

public class Receta
{
    private string _nombre; // -> Campo
    public int Id { get; init; }                     // Propiedad autoimplementada inmutable
    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre no puede estar vacío.");
            //else
            _nombre = value;
        }
    }
    public string[] Ingredientes { get; set; } = []; // Propiedad autoimplementada de ARRAY VACIO
    public int? TiempoPreparacion { get; set; }      // Propiedad autoimplementada 
    public Categoria? Categoria { get; set; }        // Propiedad autoimplementada inmutable
    public Dificultad Dificultad { get; init; }      // Propiedad autoimplementada inmutable
    public DateTime FechaCreacion { get; }           // Propiedad autoimplementada inmutable 

  public override string ToString()
  {
    return $"{Id} \n{Nombre} \n{FechaCreacion:d} \n{FechaCreacion:T}";
  }

    // Constructor 
    public Receta(int id, string nombre)
    {
        if (id < 0) throw new ArgumentOutOfRangeException(nameof(id), "El Id debe ser >= 0");  // Coge el nombre del objeto
        
        Id = id;
        Nombre = nombre;

        FechaCreacion = DateTime.Now;                // Coge la fecha del sistema para crear la recete
    }
}
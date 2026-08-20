namespace API_Usuario{}
public class Usuario
{
    private int Id;
    private string Nombre;
    private string Apellido;
    private int Edad;

    public int id { get {return Id; } set { Id = value; } }
    public string nombre { get {return Nombre; } set { Nombre = value; } }
    public string apellido { get {return Apellido; } set { Apellido = value; } }
    public int edad { get {return Edad; } set { Edad = value; } }
}

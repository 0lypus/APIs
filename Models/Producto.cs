namespace API_Producto{}
public class Producto
{
    private int Id;
    private string Nombre;
    private int Precio;
    private int Stock;
    private string Categoria;

    public int id { get {return Id; } set { Id = value; } }
    public string nombre { get {return Nombre; } set { Nombre = value; } }
    public int precio { get {return Precio; } set { Precio = value; } }
    public int stock { get {return Stock; } set { Stock = value; } }
    public string categoria { get {return Categoria; } set { Categoria = value; } }
}

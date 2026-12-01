var libro1 = new Libro("Cien años de soledad", "García Márquez");
var libro2 = new Libro("El coronel no tiene quien le escriba");

Console.WriteLine(libro1.Descripcion());
Console.WriteLine(libro2.Descripcion());

class Libro
{
    private string titulo;
    private string autor;

    public Libro(string titulo, string autor)
    {
        this.titulo = titulo;
        this.autor = autor;
    }

    public Libro(string titulo) : this(titulo, "Anónimo")
    {
    }

    public string Descripcion()
    {
        return $"{titulo} - {autor}";
    }
}
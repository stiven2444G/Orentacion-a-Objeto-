var libro = new libro("Cien años de soledad");

libro.Prestar();
Console.WriteLine(libro.Descripcion());

class libro
{
    private string titulo;
    private bool prestado;

    public Libro(string titulo)
    {
        this.titulo = titulo;
    }

    public void Prestar() => prestado = true;

    public string Descripcion()
    {
        return $"{titulo} - {(prestado ? "prestado" : "Disponible")}"
    }
}
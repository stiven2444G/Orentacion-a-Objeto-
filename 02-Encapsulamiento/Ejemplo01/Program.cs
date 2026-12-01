var persona = new Persona
{
    Nombre = "  Ana  "
};

Console.WriteLine(persona.Nombre);
Console.WriteLine(persona.Edad);

class Persona
{
    public string Nombre
    {
        get;
        set => field = value?.Trim() ?? "";
    } = "";

    public int Edad { get; private set; }
}
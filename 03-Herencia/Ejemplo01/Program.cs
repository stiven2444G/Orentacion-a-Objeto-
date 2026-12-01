var auto = new Auto("ABC123", 4);

Console.WriteLine(auto.Describir());
Console.WriteLine(auto.Puertas);

class Vehiculo(string placa)
{
    protected string Placa { get; } = placa;

    public string Describir() => $"Vehículo {Placa}";
}

class Auto(string placa, int puertas) : Vehiculo(placa)
{
    public int Puertas { get; } = puertas;
}
Console.WriteLine(new Auto("ABC123", 4).Detalle());
Console.WriteLine(new Moto("XYZ987").Detalle());

class Vehiculo(string placa)
{
    protected string Placa { get; } = placa;

    public string Describir()
    {
        return $"Vehículo {Placa}";
    }
}

class Auto(string placa, int puertas) : Vehiculo(placa)
{
    public int Puertas { get; } = puertas;

    public string Detalle()
    {
        return $"{Describir()} con {Puertas} puertas";
    }
}

class Moto(string placa) : Vehiculo(placa)
{
    public string Detalle()
    {
        return $"{Describir()} de dos ruedas";
    }
}
var cuenta = new Ahorros("001", 500000m);
Console.WriteLine($"Cuenta: {cuenta.Id}");
Console.WriteLine($"Saldo: {cuenta.Saldo}");

class Cuenta
{
    public string Id { get; }

    public Cuenta(string id)
    {
        Id = id;
    }
}

class Ahorros : Cuenta
{
    public decimal Saldo { get; }

    public Ahorros(string id, decimal saldo)
        : base(Validar(id))
    {
        Saldo = saldo;
    }

    static string Validar(string id) =>
        string.IsNullOrWhiteSpace(id)
            ? throw new ArgumentException("id vacío")
            : id;
}
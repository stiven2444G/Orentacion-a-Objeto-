Cliente? cliente = new Cliente();

cliente?.Pedido = CrearPedido();
cliente?.Visitas += 1;

Console.WriteLine(cliente?.Pedido);
Console.WriteLine(cliente?.Visitas);

static string CrearPedido()
{
    return "Pedido creado";
}

class Cliente
{
    public string Pedido { get; set; } = "";
    public int Visitas { get; set; }
}
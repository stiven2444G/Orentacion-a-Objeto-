var gerente = new Gerente();
var jefe = new Jefe();

Console.WriteLine(gerente.Rol());
Console.WriteLine(jefe.Rol());

class Empleado
{
    public virtual string Rol() => "Empleado";
}

sealed class Gerente : Empleado
{
    public override string Rol() => "Gerente";
}

class Jefe : Empleado
{
    public sealed override string Rol() => "Jefe";
}
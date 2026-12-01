var t = new Temperatura
{
    Celsius = 100
};

Console.WriteLine(t.Fahrenheit);

class Temperatura
{
    public double Celsius
    {
        get;

        set
        {
            if (value < -273.15)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(value),
                    "Temperatura inferior al cero absoluto."
                );
            }

            field = value;
        }
    }

    public double Fahrenheit => Celsius * 9 / 5 + 32;
}
using interfaces_Csharp.Interfaces;

namespace interfaces_Csharp.Models;

public class Tarjeta : IPago
{
    public void RealizarPago(double monto)
    {
        Console.WriteLine($"El pago en tarjeta es de: {monto}.");
    }
}
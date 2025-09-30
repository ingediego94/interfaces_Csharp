using interfaces_Csharp.Interfaces;

namespace interfaces_Csharp.Models;

public class Efectivo : IPago
{
    public void RealizarPago(double monto)
    {
        Console.WriteLine($"El pago realizado en efectivo es de: {monto}.");
    }
}
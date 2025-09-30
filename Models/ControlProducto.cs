using interfaces_Csharp.Interfaces;

namespace interfaces_Csharp.Models;

public class ControlProducto : IControlInventario<Producto>
{

    private List<Producto> productoss = new List<Producto>();
    
    
    public void CrearProducto(Producto entidadProductos)
    {
        productoss.Add(entidadProductos);
        Console.WriteLine("Producto agregado exitosamente.");
    }

    
    public IEnumerable<Producto> ListarProductos()
    {
        return productoss;
    }
}
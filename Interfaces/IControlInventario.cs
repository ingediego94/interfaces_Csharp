namespace interfaces_Csharp.Interfaces;

public interface IControlInventario <T>
{
    void CrearProducto(T entidadProductos);
    IEnumerable<T> ListarProductos();
}
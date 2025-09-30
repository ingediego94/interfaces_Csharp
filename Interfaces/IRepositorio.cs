namespace interfaces_Csharp.Interfaces;

public interface IRepositorio <T>
{
    void Agregar(T entidad);
    IEnumerable<T> obtenerTodos();
}
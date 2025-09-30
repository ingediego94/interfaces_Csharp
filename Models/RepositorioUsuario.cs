using interfaces_Csharp.Interfaces;

namespace interfaces_Csharp.Models;

public class RepositorioUsuario : IRepositorio<Usuario> //ctrl dot = para traer el listado de metodos
{
    private List<Usuario> usuarios = new List<Usuario>();
    
    
    public void Agregar(Usuario entidad)
    {
        usuarios.Add(entidad);
        Console.WriteLine("Usuario agregado correctamente.");
    }

    public IEnumerable<Usuario> obtenerTodos()
    {
        return usuarios;
    }
}
using System.Runtime.Intrinsics.Arm;
using interfaces_Csharp.Interfaces;
using interfaces_Csharp.Models;

class Program
{
    public static void Main(string[] args)
    {
        // Instanciación de Carro:
        //Carro carro1 = new Carro();
        //carro1.Conducir();
        
        // Instanciación de Motocicleta:
        // Motocicleta moto1 = new Motocicleta();
        // moto1.Conducir();
        
        // Instanciacion de Reparar:
        // carro1.Reparar();

        Tesla carroTesla1 = new Tesla();
        carroTesla1.ConsumoEnergia();

        Moto motoGenerica1 = new Moto();
        motoGenerica1.ConsumoEnergia();
        
        // --------------------------

        Console.WriteLine("-----------------------");
        
        List<IPago> pagos = new List<IPago>()
        {
            new Efectivo(),
            new Tarjeta()
        };


        foreach (var pago in pagos)
        {
            pago.RealizarPago(4500);
        }

        Console.WriteLine("--------------------------");

        
        
        var repo = new RepositorioUsuario();
        repo.Agregar(new Usuario{Nombre = "Diego"});
        repo.Agregar(new Usuario{Nombre = "Sarah"});

        foreach (var r in repo.obtenerTodos())
        {
            Console.WriteLine($"User: {r.Nombre}");
        }

        Console.WriteLine("--------------------------");

        
        
        var contrInv = new ControlProducto();
        Console.WriteLine("Ingrese los datos de los nuevos productos:");
        Console.Write("Nombre producto 1:  ");
        string nombr1 = Console.ReadLine();
        
        Console.Write("Precio producto 1:");
        double prec1 = Convert.ToDouble(Console.ReadLine());

        var prod1 = new Producto
        {
            NombreProducto = nombr1,
            PrecioProducto = prec1
        };
        
        
        Console.Write("Nombre producto 2:  ");
        string nombr2 = Console.ReadLine();
        
        Console.Write("Precio producto 2:  ");
        double prec2 = Convert.ToDouble(Console.ReadLine());

        var prod2 = new Producto
        {
            NombreProducto = nombr2,
            PrecioProducto = prec2
        };
        
        
        contrInv.CrearProducto(prod1);
        contrInv.CrearProducto(prod2);


        foreach (var c in contrInv.ListarProductos())
        {
            Console.WriteLine($"Producto: {c.NombreProducto}.");
            Console.WriteLine($"Precio: {c.PrecioProducto}.\n");
        }


    }
}


// INTERFACES:
interface Ivehiculo
{
    void Conducir();
}

interface IReparable
{
    void Reparar();
}


// CLASE CARRO:
class  Carro : Ivehiculo, IReparable
{
    public void Conducir()
    {
        Console.WriteLine("El coche se esta conduciendo.");
    }

    public void Reparar()
    {
        Console.WriteLine("El coche está SIENDO REPARADO.");
    }
}


// CLASE MOTOCICLETA:
class Motocicleta : Ivehiculo
{
    public void Conducir()
    {
        Console.WriteLine("LA MOTO SE CONDUCE SOLA.");
    }
}


// CLASE REPARAR:
class Mecanico : IReparable
{
    public void Reparar()
    {
        Console.WriteLine("El mecánico esta REPARANDO el vehciculo.");
    }
}

// ---------------------
// EJERCICIO:

interface IElectrico
{
    void ConsumoEnergia();
}

class Tesla : IElectrico
{
    public void ConsumoEnergia()
    {
        Console.WriteLine("Los Teslas son electricos y consumen energia.");
    }
}

class Moto : IElectrico
{
    public void ConsumoEnergia()
    {
        Console.WriteLine("Algunas motos son electricas y consumen energía.");
    }
}
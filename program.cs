
const string NombreComercio = "KIOSCO EL RECREO";

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string cajero = Console.ReadLine();
Console.WriteLine($"Bienvenida, {cajero}. Caja abierta.");

decimal total = 0;
int cantidadProductos = 0;
int opcion;

do
{
    Console.WriteLine("¿Qué desea hacer?");
    Console.WriteLine("1 - Cargar un producto");
    Console.WriteLine("2 - Cerrar la venta");
    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.Write("Nombre del producto: ");
            string producto = Console.ReadLine();

            Console.Write("Precio: ");
            decimal precio = decimal.Parse(Console.ReadLine());

            Console.WriteLine($"Producto cargado: {producto} - ${precio}");

            total += precio;
            cantidadProductos++;
            break;

        case 2:
            Console.WriteLine("Cerrando la venta...");
            break;

        default:
            Console.WriteLine("Opción inválida, intente de nuevo.");
            break;
    }
} while (opcion != 2);

Console.WriteLine($"Productos cargados: {cantidadProductos}");
Console.WriteLine($"Total: {total}");

Console.ReadLine();

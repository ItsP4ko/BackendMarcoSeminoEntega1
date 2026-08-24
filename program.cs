// ETAPA 4 — Descuento por monto (esta etapa va en la rama "descuentos")
const string NombreComercio = "KIOSCO EL RECREO";
const decimal DescuentoMayor = 0.10m; // más de 50000
const decimal DescuentoMenor = 0.05m; // más de 20000

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string cajero = Console.ReadLine();
Console.WriteLine($"Bienvenida, {cajero}. Caja abierta.");

decimal subtotal = 0;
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

            subtotal += precio;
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

// Descuento por monto (de mayor a menor: el orden importa)
decimal descuento = 0;

if (subtotal > 50000)
{
    descuento = subtotal * DescuentoMayor;
}
else if (subtotal > 20000)
{
    descuento = subtotal * DescuentoMenor;
}

decimal total = subtotal - descuento;

Console.WriteLine($"Productos cargados: {cantidadProductos}");
Console.WriteLine($"Subtotal: {subtotal}");
Console.WriteLine($"Descuento: {descuento}");
Console.WriteLine($"Total: {total}");

Console.ReadLine();


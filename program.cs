const string NombreComercio = "KIOSCO EL RECREO";
const decimal DescuentoMayor = 0.10m;    // más de 50000
const decimal DescuentoMenor = 0.05m;    // más de 20000
const decimal DescuentoEfectivo = 0.10m; // pago en efectivo
const decimal RecargoCredito = 0.15m;    // pago con crédito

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

// Descuento por monto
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

// Medio de pago
decimal recargo = 0;
bool medioValido = false;

do
{
    Console.WriteLine("Medio de pago:");
    Console.WriteLine("1 - Efectivo");
    Console.WriteLine("2 - Débito");
    Console.WriteLine("3 - Crédito");
    int medioPago = int.Parse(Console.ReadLine());

    switch (medioPago)
    {
        case 1:
            decimal descuentoEfectivo = total * DescuentoEfectivo;
            descuento += descuentoEfectivo;
            total -= descuentoEfectivo;
            medioValido = true;
            break;

        case 2:
            medioValido = true;
            break;

        case 3:
            recargo = total * RecargoCredito;
            total += recargo;
            medioValido = true;
            break;

        default:
            Console.WriteLine("Opción inválida, intente de nuevo.");
            break;
    }
} while (!medioValido);

// Ticket final: la línea de guiones se genera con un for
string linea = "";
for (int i = 0; i < 30; i++)
{
    linea += "-";
}

Console.WriteLine(linea);
Console.WriteLine($"       {NombreComercio}");
Console.WriteLine(linea);
Console.WriteLine($"Cajero: {cajero}");
Console.WriteLine($"Productos: {cantidadProductos}");
Console.WriteLine($"Subtotal: {subtotal}");
Console.WriteLine($"Descuento: {descuento}");
Console.WriteLine($"Recargo: {recargo}");
Console.WriteLine(linea);
Console.WriteLine($"TOTAL: {total}");
Console.WriteLine(linea);

Console.ReadLine();

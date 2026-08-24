const string NombreComercio = "KIOSCO EL RECREO";

Console.WriteLine($"=== {NombreComercio} ===");
Console.Write("Nombre del cajero: ");
string cajero = Console.ReadLine();
Console.WriteLine($"Bienvenida, {cajero}. Caja abierta.");

Console.Write("Nombre del producto: ");
string producto = Console.ReadLine();

Console.Write("Precio: ");
decimal precio = decimal.Parse(Console.ReadLine());

Console.WriteLine($"Producto cargado: {producto} - ${precio}");

Console.ReadLine();
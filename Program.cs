//Polimorfismo
// practica
List<Figura> figuras = [new Figura(), new Rectangulo(2, 3), new Triangulo(4, 5)];
foreach (var f in figuras)
{
	Console.WriteLine("Nombre: " + f.Nombre() + ", Área: " + f.Area());
}

//reto1
Console.WriteLine(Describir(42));
Console.WriteLine(Describir("hola"));
Console.WriteLine(Describir(null));
Console.WriteLine(Describir(3.5));
static string Describir(object? o) => o switch
{
    int n => $"entero {n}",
    string s => $"texto {s}",
    null => "nada",
    _ => "otro"
};

//reto 2
Console.WriteLine(new Producto("Café", 4500));

//Abstracción e interfaces
// practica
Notificador[] canales = [new Email("ana@mail.com"), new Sms("3001234567")];
foreach (var c in canales)
 c.Notificar("Tu pedido salió");

//reto 1
IDescontable item = new CamisetaConDescuento(50_000m);
Console.WriteLine(item.PrecioConDescuento(20));

//reto 2
var r = new Robot();
r.Mover();
r.Hablar();

//Composición y asociaciones
// practica
var carrito = new Carrito();
carrito.Agregar("Café", 4500m);
carrito.Agregar("Pan", 2500m);
Console.WriteLine($"{carrito.Items.Count} ítems, total {carrito.Total}");

//reto 1}
new Servicio(new ConsoleLogger()).Ejecutar();
interface IDescontable
{
    decimal PrecioConDescuento(decimal porcentaje);
}

class CamisetaConDescuento(decimal precio) : IDescontable
{
    public decimal PrecioConDescuento(decimal porcentaje) =>
        precio - (precio * porcentaje / 100m);
}
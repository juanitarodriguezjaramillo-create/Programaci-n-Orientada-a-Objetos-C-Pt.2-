class Figura {
    public virtual string Nombre() => "Figura genérica";
    public virtual double Area() => 0;
}

class Rectangulo : Figura
{
    private readonly double ancho;
    private readonly double alto;

    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }

    public override string Nombre() => "Rectángulo";
    public override double Area() => ancho * alto;
}

class Triangulo : Figura
{
    private readonly double b;
    private readonly double h;

    public Triangulo(double b, double h)
    {
        this.b = b;
        this.h = h;
    }

    public override string Nombre() => "Triángulo";
    public override double Area() => b * h / 2;
}


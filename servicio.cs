interface ILogger { void Log(string mensaje); }
class ConsoleLogger : ILogger
{
    public void Log(string mensaje) => Console.WriteLine("LOG: " + mensaje);
}
class Servicio
{
    private readonly ILogger logger;
    public Servicio(ILogger logger) => this.logger = logger;
    public void Ejecutar() => logger.Log("Servicio ejecutado");
}
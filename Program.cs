if (args.Length == 0)
{
    Console.WriteLine("Uso: dotnet run -- postgres|mysql|sqlserver");
    return;
}

try
{
    IAccesoDatos accesoDatos = FabricaMotor.Crear(args[0]);

    Console.WriteLine($"Motor seleccionado: {args[0]}");

    accesoDatos.CrearEstructura();
    accesoDatos.InsertarDatosPrueba();
    accesoDatos.EjecutarOperaciones();
    accesoDatos.DemostrarRollback();
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
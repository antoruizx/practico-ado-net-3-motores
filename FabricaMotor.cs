public static class FabricaMotor
{
    public static IAccesoDatos Crear(string motor)
    {
        return motor.ToLower() switch
        {
            "postgres" => new PostgresAccesoDatos(),
            "mysql" => new MySqlAccesoDatos(),
            "sqlserver" => new SqlServerAccesoDatos(),
            _ => throw new ArgumentException("Motor de base de datos no válido.")
        };
    }
}
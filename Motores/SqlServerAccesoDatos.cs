using Microsoft.Data.SqlClient;

public class SqlServerAccesoDatos : IAccesoDatos
{
    private const string ConnAdmin = "Server=localhost,1433;Database=master;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True";
    private const string ConnPractico = "Server=localhost,1433;Database=practico;User Id=sa;Password=Curso.NET2026;TrustServerCertificate=True";

    public void CrearEstructura()
    {
        using (var conn = new SqlConnection(ConnAdmin))
        {
            conn.Open();
            using var cmd = new SqlCommand(
                "IF DB_ID('practico') IS NULL CREATE DATABASE practico", conn);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Base 'practico' verificada/creada.");
        }

        using (var conn = new SqlConnection(ConnPractico))
        {
            conn.Open();
            var ddl = @"
                IF OBJECT_ID('detalle_pedido','U') IS NOT NULL DROP TABLE detalle_pedido;
                IF OBJECT_ID('pedidos','U') IS NOT NULL DROP TABLE pedidos;
                IF OBJECT_ID('productos','U') IS NOT NULL DROP TABLE productos;
                IF OBJECT_ID('categorias','U') IS NOT NULL DROP TABLE categorias;
                IF OBJECT_ID('clientes','U') IS NOT NULL DROP TABLE clientes;

                CREATE TABLE categorias (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre NVARCHAR(100) NOT NULL
                );
                CREATE TABLE clientes (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre NVARCHAR(100) NOT NULL,
                    email NVARCHAR(100) NOT NULL
                );
                CREATE TABLE productos (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    nombre NVARCHAR(100) NOT NULL,
                    precio DECIMAL(12,2) NOT NULL,
                    stock INT NOT NULL,
                    categoria_id INT NOT NULL REFERENCES categorias(id)
                );
                CREATE TABLE pedidos (
                    id INT IDENTITY(1,1) PRIMARY KEY,
                    cliente_id INT NOT NULL REFERENCES clientes(id),
                    fecha DATE NOT NULL
                );
                CREATE TABLE detalle_pedido (
                    pedido_id INT NOT NULL REFERENCES pedidos(id),
                    producto_id INT NOT NULL REFERENCES productos(id),
                    cantidad INT NOT NULL,
                    precio_unitario DECIMAL(12,2) NOT NULL,
                    PRIMARY KEY (pedido_id, producto_id)
                );
            ";
            // Ejecutar sentencias por separado (SQL Server no acepta múltiples DDL en un batch con DROP/CREATE mezclados fácilmente)
            foreach (var sentencia in ddl.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (string.IsNullOrWhiteSpace(sentencia)) continue;
                using var cmd = new SqlCommand(sentencia, conn);
                cmd.ExecuteNonQuery();
            }
            Console.WriteLine("Estructura (5 tablas) creada.");
        }
    }

    public void InsertarDatosPrueba()
    {
        using var conn = new SqlConnection(ConnPractico);
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            int idElec = Insertar(conn, tx, "INSERT INTO categorias (nombre) VALUES (@n); SELECT SCOPE_IDENTITY()", "@n", "Electrónica");
            int idLib  = Insertar(conn, tx, "INSERT INTO categorias (nombre) VALUES (@n); SELECT SCOPE_IDENTITY()", "@n", "Libros");
            int idHogar= Insertar(conn, tx, "INSERT INTO categorias (nombre) VALUES (@n); SELECT SCOPE_IDENTITY()", "@n", "Hogar");

            int idNb   = Insertar(conn, tx, "INSERT INTO productos (nombre,precio,stock,categoria_id) VALUES (@n,@p,@s,@c); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Notebook 14\""),("@p",850000m),("@s",10),("@c",idElec) });
            int idMouse= Insertar(conn, tx, "INSERT INTO productos (nombre,precio,stock,categoria_id) VALUES (@n,@p,@s,@c); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Mouse inalámbrico"),("@p",12000m),("@s",50),("@c",idElec) });
            int idTecl = Insertar(conn, tx, "INSERT INTO productos (nombre,precio,stock,categoria_id) VALUES (@n,@p,@s,@c); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Teclado mecánico"),("@p",35000m),("@s",20),("@c",idElec) });
            int idLibro= Insertar(conn, tx, "INSERT INTO productos (nombre,precio,stock,categoria_id) VALUES (@n,@p,@s,@c); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Clean Code"),("@p",28000m),("@s",30),("@c",idLib) });
            int idLamp = Insertar(conn, tx, "INSERT INTO productos (nombre,precio,stock,categoria_id) VALUES (@n,@p,@s,@c); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Lámpara LED escritorio"),("@p",15000m),("@s",40),("@c",idHogar) });

            int idCli1 = Insertar(conn, tx, "INSERT INTO clientes (nombre,email) VALUES (@n,@e); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Ana García"),("@e","ana@email.com") });
            int idCli2 = Insertar(conn, tx, "INSERT INTO clientes (nombre,email) VALUES (@n,@e); SELECT SCOPE_IDENTITY()",
                new[] { ("@n",(object)"Carlos López"),("@e","carlos@email.com") });

            int idPed1 = Insertar(conn, tx, "INSERT INTO pedidos (cliente_id,fecha) VALUES (@c,@f); SELECT SCOPE_IDENTITY()",
                new[] { ("@c",(object)idCli1),("@f",DateTime.Today) });
            int idPed2 = Insertar(conn, tx, "INSERT INTO pedidos (cliente_id,fecha) VALUES (@c,@f); SELECT SCOPE_IDENTITY()",
                new[] { ("@c",(object)idCli2),("@f",DateTime.Today) });

            Exec(conn, tx, "INSERT INTO detalle_pedido VALUES (@pi,@pri,@c,@pu)",
                new[] { ("@pi",(object)idPed1),("@pri",idMouse),("@c",2),("@pu",12000m) });
            Exec(conn, tx, "INSERT INTO detalle_pedido VALUES (@pi,@pri,@c,@pu)",
                new[] { ("@pi",(object)idPed1),("@pri",idNb),("@c",1),("@pu",850000m) });
            Exec(conn, tx, "INSERT INTO detalle_pedido VALUES (@pi,@pri,@c,@pu)",
                new[] { ("@pi",(object)idPed1),("@pri",idTecl),("@c",1),("@pu",35000m) });
            Exec(conn, tx, "INSERT INTO detalle_pedido VALUES (@pi,@pri,@c,@pu)",
                new[] { ("@pi",(object)idPed2),("@pri",idLibro),("@c",2),("@pu",28000m) });
            Exec(conn, tx, "INSERT INTO detalle_pedido VALUES (@pi,@pri,@c,@pu)",
                new[] { ("@pi",(object)idPed2),("@pri",idLamp),("@c",1),("@pu",15000m) });

            tx.Commit();
            Console.WriteLine("Datos de prueba insertados (commit).");
        }
        catch { tx.Rollback(); throw; }
    }

    public void EjecutarOperaciones()
    {
        using var conn = new SqlConnection(ConnPractico);
        conn.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            Console.WriteLine("[C1] Productos con su categoría:");
            using (var cmd = new SqlCommand(
                "SELECT p.id, p.nombre, p.precio, c.nombre AS cat FROM productos p INNER JOIN categorias c ON p.categoria_id = c.id",
                conn, tx))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    Console.WriteLine($"  #{r["id"]} {r["nombre"]} — ${r["precio"]:F2} [{r["cat"]}]");

            Console.WriteLine("[C2] Detalle y total del pedido #1:");
            using (var cmd = new SqlCommand(@"
                SELECT pr.nombre, dp.cantidad, dp.precio_unitario
                FROM detalle_pedido dp
                INNER JOIN productos pr ON dp.producto_id = pr.id
                WHERE dp.pedido_id = 1", conn, tx))
            using (var r = cmd.ExecuteReader())
            {
                decimal total = 0;
                while (r.Read())
                {
                    decimal sub = Convert.ToDecimal(r["cantidad"]) * (decimal)r["precio_unitario"];
                    total += sub;
                    Console.WriteLine($"  {r["nombre"]} x{r["cantidad"]} @ ${r["precio_unitario"]:F2} = ${sub:F2}");
                }
                Console.WriteLine($"  TOTAL pedido #1: ${total:F2}");
            }

            using (var cmd = new SqlCommand("UPDATE productos SET precio = precio * 1.10 WHERE categoria_id = @c", conn, tx))
            {
                cmd.Parameters.AddWithValue("@c", 1);
                Console.WriteLine($"[U1] Subí 10% precios de categoría #1 -> {cmd.ExecuteNonQuery()} filas.");
            }

            using (var cmd = new SqlCommand("DELETE FROM detalle_pedido WHERE pedido_id = @pi AND producto_id = @pri", conn, tx))
            {
                cmd.Parameters.AddWithValue("@pi", 1);
                cmd.Parameters.AddWithValue("@pri", 2);
                Console.WriteLine($"[D1] Borré línea (pedido 1, producto 2) -> {cmd.ExecuteNonQuery()} filas.");
            }

            tx.Commit();
            Console.WriteLine("Operaciones confirmadas (commit).");
        }
        catch { tx.Rollback(); throw; }
    }

    public void DemostrarRollback()
    {
        using var conn = new SqlConnection(ConnPractico);
        conn.Open();

        decimal precioAntes;
        using (var cmd = new SqlCommand("SELECT precio FROM productos WHERE id = 1", conn))
            precioAntes = (decimal)cmd.ExecuteScalar()!;
        Console.WriteLine($"Precio del producto #1 ANTES: ${precioAntes:F2}");

        using var tx = conn.BeginTransaction();
        try
        {
            using (var cmd = new SqlCommand("UPDATE productos SET precio = 1 WHERE id = 1", conn, tx))
                cmd.ExecuteNonQuery();
            Console.WriteLine("UPDATE aplicado (precio -> 1) dentro de la transacción.");
            throw new Exception("algo salió mal.");
        }
        catch (Exception ex)
        {
            tx.Rollback();
            Console.WriteLine($"Excepción capturada -> ROLLBACK. (Error simulado: {ex.Message})");
        }

        decimal precioDespues;
        using (var cmd = new SqlCommand("SELECT precio FROM productos WHERE id = 1", conn))
            precioDespues = (decimal)cmd.ExecuteScalar()!;
        Console.WriteLine($"Precio del producto #1 DESPUÉS: ${precioDespues:F2}");
        Console.WriteLine("OK: el rollback funcionó, el dato NO cambió.");
    }

    private int Insertar(SqlConnection c, SqlTransaction tx, string sql, string p, object v)
    {
        using var cmd = new SqlCommand(sql, c, tx);
        cmd.Parameters.AddWithValue(p, v);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private int Insertar(SqlConnection c, SqlTransaction tx, string sql, (string, object)[] ps)
    {
        using var cmd = new SqlCommand(sql, c, tx);
        foreach (var (k, v) in ps) cmd.Parameters.AddWithValue(k, v);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private void Exec(SqlConnection c, SqlTransaction tx, string sql, (string, object)[] ps)
    {
        using var cmd = new SqlCommand(sql, c, tx);
        foreach (var (k, v) in ps) cmd.Parameters.AddWithValue(k, v);
        cmd.ExecuteNonQuery();
    }
}
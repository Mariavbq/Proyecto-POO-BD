using Microsoft.Data.SqlClient;

public class Sistema
{
    ConexionBD conexionBD = new ConexionBD();

    public void Agregar()
    {
        Console.Write("Id: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        SqlConnection conexion = conexionBD.ObtenerConexion();
        conexion.Open();

        string sql = "INSERT INTO Estudiantes(Id,Nombre) VALUES(@Id,@Nombre)";

        SqlCommand cmd = new SqlCommand(sql, conexion);

        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Nombre", nombre);

        cmd.ExecuteNonQuery();

        conexion.Close();

        Console.WriteLine("Estudiante agregado.");
    }

    public void Listar()
    {
        SqlConnection conexion = conexionBD.ObtenerConexion();
        conexion.Open();

        SqlCommand cmd = new SqlCommand("SELECT * FROM Estudiantes", conexion);

        SqlDataReader lector = cmd.ExecuteReader();

        while (lector.Read())
        {
            Console.WriteLine($"{lector["Id"]} - {lector["Nombre"]}");
        }

        conexion.Close();
    }

    public void Buscar()
    {
        Console.Write("Digite el Id: ");

        int id = Convert.ToInt32(Console.ReadLine());

        SqlConnection conexion = conexionBD.ObtenerConexion();
        conexion.Open();

        SqlCommand cmd = new SqlCommand("SELECT * FROM Estudiantes WHERE Id=@Id", conexion);

        cmd.Parameters.AddWithValue("@Id", id);

        SqlDataReader lector = cmd.ExecuteReader();

        if (lector.Read())
        {
            Console.WriteLine($"Id: {lector["Id"]}");
            Console.WriteLine($"Nombre: {lector["Nombre"]}");
        }
        else
        {
            Console.WriteLine("No encontrado");
        }

        conexion.Close();
    }

    public void Modificar()
    {
        Console.Write("Id: ");

        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Nuevo nombre: ");

        string nombre = Console.ReadLine();

        SqlConnection conexion = conexionBD.ObtenerConexion();

        conexion.Open();

        SqlCommand cmd = new SqlCommand("UPDATE Estudiantes SET Nombre=@Nombre WHERE Id=@Id", conexion);

        cmd.Parameters.AddWithValue("@Id", id);
        cmd.Parameters.AddWithValue("@Nombre", nombre);

        cmd.ExecuteNonQuery();

        conexion.Close();

        Console.WriteLine("Actualizado.");
    }

    public void Eliminar()
    {
        Console.Write("Id: ");

        int id = Convert.ToInt32(Console.ReadLine());

        SqlConnection conexion = conexionBD.ObtenerConexion();

        conexion.Open();

        SqlCommand cmd = new SqlCommand("DELETE FROM Estudiantes WHERE Id=@Id", conexion);

        cmd.Parameters.AddWithValue("@Id", id);

        cmd.ExecuteNonQuery();

        conexion.Close();

        Console.WriteLine("Eliminado.");
    }
}
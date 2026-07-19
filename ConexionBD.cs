using Microsoft.Data.SqlClient;

public class ConexionBD
{
    private string conexion =
        @"Server=CCJ-COR\SQLEXPRESS;Database=SistemaEstudiantesDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public SqlConnection ObtenerConexion()
    {
        return new SqlConnection(conexion);
    }
}
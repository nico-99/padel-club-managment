using Entity;
using System.Data.SqlClient;

namespace Mapper
{
    public class ClienteMapper
    {
        public static Cliente Map(SqlDataReader reader)
        {
            Cliente cliente = new Cliente();
            cliente.IdCliente = Convert.ToInt32(reader["ID_CLIENTE"].ToString());
            cliente.Nombre = reader["NOMBRE"].ToString();
            cliente.Apellido = reader["APELLIDO"].ToString();
            cliente.Dni = reader["DNI"].ToString();
            cliente.Telefono = reader["TELEFONO"].ToString();
            return cliente;
        }
    }
}

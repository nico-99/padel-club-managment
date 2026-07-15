using Entity;
using Mapper;
using System.Data.SqlClient;

namespace DAL
{
    public class ClienteDao
    {
        public void CargarCliente(Cliente cliente)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "INSERT INTO CLIENTE (NOMBRE, APELLIDO, DNI, TELEFONO) VALUES (@nombre, @apellido, @dni, @telefono)";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@nombre", cliente.Nombre);
                        command.Parameters.AddWithValue("@apellido", cliente.Apellido);
                        command.Parameters.AddWithValue("@dni", cliente.Dni);
                        command.Parameters.AddWithValue("@telefono", cliente.Telefono);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<Cliente> GetAll()
        {
            try
            {
                List<Cliente> clientes = new List<Cliente>();
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_CLIENTE, NOMBRE, APELLIDO, DNI, TELEFONO FROM CLIENTE";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                clientes.Add(ClienteMapper.Map(reader));
                            }
                        }
                    }
                }
                return clientes;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Cliente GetById(int id)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_CLIENTE, NOMBRE, APELLIDO, DNI, TELEFONO FROM CLIENTE WHERE ID_CLIENTE = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return ClienteMapper.Map(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Cliente GetByDni(string dni)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_CLIENTE, NOMBRE, APELLIDO, DNI, TELEFONO FROM CLIENTE WHERE DNI = @dni";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@dni", dni);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return ClienteMapper.Map(reader);
                            }
                        }
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void Update(Cliente cliente)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "UPDATE CLIENTE SET NOMBRE = @nombre, APELLIDO = @apellido, DNI = @dni, TELEFONO = @telefono WHERE ID_CLIENTE = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@nombre", cliente.Nombre);
                        command.Parameters.AddWithValue("@apellido", cliente.Apellido);
                        command.Parameters.AddWithValue("@dni", cliente.Dni);
                        command.Parameters.AddWithValue("@telefono", cliente.Telefono);
                        command.Parameters.AddWithValue("@id", cliente.IdCliente);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteById(int id)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "DELETE FROM CLIENTE WHERE ID_CLIENTE = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

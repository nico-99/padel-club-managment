using Entity;
using Mapper;
using System.Data.SqlClient;

namespace DAL
{
    public class CanchaDao
    {
        public void CargarCancha(Cancha cancha)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "INSERT INTO CANCHA (NUMERO, PRECIO_HORA) VALUES (@numero, @precio)";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@numero", cancha.Numero);
                        command.Parameters.AddWithValue("@precio", cancha.PrecioHora);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<Cancha> GetAll()
        {
            try
            {
                List<Cancha> canchas = new List<Cancha>();
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_CANCHA, NUMERO, PRECIO_HORA FROM CANCHA ORDER BY NUMERO";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                canchas.Add(CanchaMapper.Map(reader));
                            }
                        }
                    }
                }
                return canchas;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Cancha GetById(int id)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_CANCHA, NUMERO, PRECIO_HORA FROM CANCHA WHERE ID_CANCHA = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return CanchaMapper.Map(reader);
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
    }
}

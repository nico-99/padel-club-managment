using Entity;
using Mapper;
using System.Data.SqlClient;

namespace DAL
{
    public class ReservaDao
    {
        private ClienteDao clienteDao = new ClienteDao();
        private CanchaDao canchaDao = new CanchaDao();

        public void CargarReserva(Reserva reserva)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "INSERT INTO RESERVA (ID_CLIENTE, ID_CANCHA, FECHA_HORA_INICIO, DURACION_HORAS, MONTO_TOTAL, ESTADO) VALUES (@idCliente, @idCancha, @fechaHora, @duracion, @monto, @estado)";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@idCliente", reserva.Cliente.IdCliente);
                        command.Parameters.AddWithValue("@idCancha", reserva.Cancha.IdCancha);
                        command.Parameters.AddWithValue("@fechaHora", reserva.FechaHoraInicio);
                        command.Parameters.AddWithValue("@duracion", reserva.DuracionHoras);
                        command.Parameters.AddWithValue("@monto", reserva.MontoTotal);
                        command.Parameters.AddWithValue("@estado", reserva.Estado);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<Reserva> GetAll()
        {
            try
            {
                List<Reserva> reservas = new List<Reserva>();
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_RESERVA, ID_CLIENTE, ID_CANCHA, FECHA_HORA_INICIO, DURACION_HORAS, MONTO_TOTAL, ESTADO FROM RESERVA ORDER BY FECHA_HORA_INICIO DESC";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int idCliente = Convert.ToInt32(reader["ID_CLIENTE"]);
                                int idCancha = Convert.ToInt32(reader["ID_CANCHA"]);
                                Cliente cliente = clienteDao.GetById(idCliente);
                                Cancha cancha = canchaDao.GetById(idCancha);
                                reservas.Add(ReservaMapper.Map(reader, cliente, cancha));
                            }
                        }
                    }
                }
                return reservas;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public Reserva GetById(int id)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "SELECT ID_RESERVA, ID_CLIENTE, ID_CANCHA, FECHA_HORA_INICIO, DURACION_HORAS, MONTO_TOTAL, ESTADO FROM RESERVA WHERE ID_RESERVA = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int idCliente = Convert.ToInt32(reader["ID_CLIENTE"]);
                                int idCancha = Convert.ToInt32(reader["ID_CANCHA"]);
                                Cliente cliente = clienteDao.GetById(idCliente);
                                Cancha cancha = canchaDao.GetById(idCancha);
                                return ReservaMapper.Map(reader, cliente, cancha);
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

        // Verifica si existe alguna reserva confirmada que se superponga con el rango solicitado
        public bool ExisteConflictoDeHorario(int idCancha, DateTime inicio, int duracionHoras)
        {
            try
            {
                DateTime fin = inicio.AddHours(duracionHoras);
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    // Dos rangos [a,b] y [c,d] se superponen si a < d y c < b
                    string query = @"
                        SELECT COUNT(*)
                        FROM RESERVA
                        WHERE ID_CANCHA = @idCancha
                          AND ESTADO = 'Confirmada'
                          AND FECHA_HORA_INICIO < @fin
                          AND DATEADD(HOUR, DURACION_HORAS, FECHA_HORA_INICIO) > @inicio";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@idCancha", idCancha);
                        command.Parameters.AddWithValue("@inicio", inicio);
                        command.Parameters.AddWithValue("@fin", fin);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CancelarReserva(int idReserva)
        {
            try
            {
                using (SqlConnection conexion = new SqlConnection(ConectionUtils.GetConnectionString()))
                {
                    conexion.Open();
                    string query = "UPDATE RESERVA SET ESTADO = 'Cancelada' WHERE ID_RESERVA = @id";
                    using (SqlCommand command = new SqlCommand(query, conexion))
                    {
                        command.Parameters.AddWithValue("@id", idReserva);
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

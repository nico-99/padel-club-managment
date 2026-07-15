using Entity;
using System.Data.SqlClient;

namespace Mapper
{
    public class ReservaMapper
    {
        public static Reserva Map(SqlDataReader reader, Cliente cliente, Cancha cancha)
        {
            Reserva reserva = new Reserva
            {
                IdReserva = Convert.ToInt32(reader["ID_RESERVA"].ToString()),
                Cliente = cliente,
                Cancha = cancha,
                FechaHoraInicio = Convert.ToDateTime(reader["FECHA_HORA_INICIO"].ToString()),
                DuracionHoras = Convert.ToInt32(reader["DURACION_HORAS"].ToString()),
                MontoTotal = Convert.ToDecimal(reader["MONTO_TOTAL"].ToString()),
                Estado = reader["ESTADO"].ToString()
            };
            return reserva;
        }
    }
}

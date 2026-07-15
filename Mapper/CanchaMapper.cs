using Entity;
using System.Data.SqlClient;

namespace Mapper
{
    public class CanchaMapper
    {
        public static Cancha Map(SqlDataReader reader)
        {
            Cancha cancha = new Cancha();
            cancha.IdCancha = Convert.ToInt32(reader["ID_CANCHA"].ToString());
            cancha.Numero = Convert.ToInt32(reader["NUMERO"].ToString());
            cancha.PrecioHora = Convert.ToDecimal(reader["PRECIO_HORA"].ToString());
            return cancha;
        }
    }
}

using DAL;
using Entity;
using System.Transactions;

namespace BLL
{
    public class CanchaBusiness
    {
        private CanchaDao canchaDao = new CanchaDao();

        public List<Cancha> GetAll()
        {
            try
            {
                return canchaDao.GetAll();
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
                return canchaDao.GetById(id);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CargarCancha(Cancha cancha)
        {
            try
            {
                using (var trx = new TransactionScope())
                {
                    if (cancha.Numero <= 0)
                    {
                        throw new Exception("El numero de cancha debe ser mayor a cero");
                    }
                    if (cancha.PrecioHora <= 0)
                    {
                        throw new Exception("El precio por hora debe ser mayor a cero");
                    }

                    canchaDao.CargarCancha(cancha);
                    trx.Complete();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}

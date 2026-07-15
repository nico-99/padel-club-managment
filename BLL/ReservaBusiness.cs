using DAL;
using Entity;
using System.Transactions;

namespace BLL
{
    public class ReservaBusiness
    {
        private ReservaDao reservaDao = new ReservaDao();
        private ClienteDao clienteDao = new ClienteDao();
        private CanchaDao canchaDao = new CanchaDao();

        public List<Reserva> GetAll()
        {
            try
            {
                return reservaDao.GetAll();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CargarReserva(Reserva reserva)
        {
            try
            {
                using (var trx = new TransactionScope())
                {
                    // Validar cliente
                    if (reserva.Cliente == null || reserva.Cliente.IdCliente <= 0)
                    {
                        throw new Exception("Debe seleccionar un cliente");
                    }
                    Cliente clienteFromDb = clienteDao.GetById(reserva.Cliente.IdCliente);
                    if (clienteFromDb == null)
                    {
                        throw new Exception("El cliente seleccionado no existe");
                    }

                    // Validar cancha
                    if (reserva.Cancha == null || reserva.Cancha.IdCancha <= 0)
                    {
                        throw new Exception("Debe seleccionar una cancha");
                    }
                    Cancha canchaFromDb = canchaDao.GetById(reserva.Cancha.IdCancha);
                    if (canchaFromDb == null)
                    {
                        throw new Exception("La cancha seleccionada no existe");
                    }

                    // Validar duracion
                    if (reserva.DuracionHoras < 1 || reserva.DuracionHoras > 3)
                    {
                        throw new Exception("La duracion debe ser de 1 a 3 horas");
                    }

                    // Validar que no sea en el pasado
                    if (reserva.FechaHoraInicio < DateTime.Now)
                    {
                        throw new Exception("No se puede reservar en una fecha u hora pasada");
                    }

                    // Validar conflicto de horarios (dentro de la transaccion)
                    bool hayConflicto = reservaDao.ExisteConflictoDeHorario(
                        canchaFromDb.IdCancha,
                        reserva.FechaHoraInicio,
                        reserva.DuracionHoras);
                    if (hayConflicto)
                    {
                        throw new Exception("La cancha ya se encuentra reservada en ese horario");
                    }

                    // Calcular monto total automaticamente
                    reserva.MontoTotal = canchaFromDb.PrecioHora * reserva.DuracionHoras;
                    reserva.Estado = "Confirmada";
                    reserva.Cancha = canchaFromDb;
                    reserva.Cliente = clienteFromDb;

                    reservaDao.CargarReserva(reserva);
                    trx.Complete();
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
                Reserva reservaFromDb = reservaDao.GetById(idReserva);
                using (var trx = new TransactionScope())
                {
                    if (reservaFromDb == null)
                    {
                        throw new Exception("No existe la reserva solicitada");
                    }
                    if (reservaFromDb.Estado == "Cancelada")
                    {
                        throw new Exception("La reserva ya se encuentra cancelada");
                    }
                    reservaDao.CancelarReserva(idReserva);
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

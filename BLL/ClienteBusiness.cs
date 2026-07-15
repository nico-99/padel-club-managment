using DAL;
using Entity;
using System.Transactions;

namespace BLL
{
    public class ClienteBusiness
    {
        private ClienteDao clienteDao = new ClienteDao();

        public List<Cliente> GetAll()
        {
            try
            {
                return clienteDao.GetAll();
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
                return clienteDao.GetById(id);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CargarCliente(Cliente cliente)
        {
            try
            {
                using (var trx = new TransactionScope())
                {
                    ValidarDatosBasicos(cliente);

                    Cliente existente = clienteDao.GetByDni(cliente.Dni);
                    if (existente != null)
                    {
                        throw new Exception("Ya existe un cliente registrado con ese DNI");
                    }

                    clienteDao.CargarCliente(cliente);
                    trx.Complete();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void Update(int idCliente, string nombre, string apellido, string dni, string telefono)
        {
            try
            {
                Cliente clienteFromDb = clienteDao.GetById(idCliente);
                using (var trx = new TransactionScope())
                {
                    if (clienteFromDb == null)
                    {
                        throw new Exception("No existe el cliente solicitado en la base de datos");
                    }

                    clienteFromDb.Nombre = nombre;
                    clienteFromDb.Apellido = apellido;
                    clienteFromDb.Telefono = telefono;

                    // Si el DNI cambio, verificar que el nuevo no este en uso por otro cliente
                    if (clienteFromDb.Dni != dni)
                    {
                        Cliente conMismoDni = clienteDao.GetByDni(dni);
                        if (conMismoDni != null && conMismoDni.IdCliente != idCliente)
                        {
                            throw new Exception("Ya existe otro cliente con ese DNI");
                        }
                        clienteFromDb.Dni = dni;
                    }

                    ValidarDatosBasicos(clienteFromDb);

                    clienteDao.Update(clienteFromDb);
                    trx.Complete();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteById(int idCliente)
        {
            try
            {
                Cliente clienteFromDb = clienteDao.GetById(idCliente);
                using (var trx = new TransactionScope())
                {
                    if (clienteFromDb == null)
                    {
                        throw new Exception("No existe el cliente solicitado en la base de datos");
                    }
                    clienteDao.DeleteById(idCliente);
                    trx.Complete();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void ValidarDatosBasicos(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nombre) || cliente.Nombre.Length < 2)
            {
                throw new Exception("El nombre debe tener al menos 2 caracteres");
            }
            if (string.IsNullOrWhiteSpace(cliente.Apellido) || cliente.Apellido.Length < 2)
            {
                throw new Exception("El apellido debe tener al menos 2 caracteres");
            }
            if (string.IsNullOrWhiteSpace(cliente.Dni))
            {
                throw new Exception("El DNI no puede estar vacio");
            }
            if (string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                throw new Exception("El telefono no puede estar vacio");
            }
        }
    }
}

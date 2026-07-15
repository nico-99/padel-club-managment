namespace Entity
{
    public class Reserva
    {
        public int IdReserva { get; set; }
        public Cliente Cliente { get; set; }
        public Cancha Cancha { get; set; }
        public DateTime FechaHoraInicio { get; set; }
        public int DuracionHoras { get; set; }
        public decimal MontoTotal { get; set; }
        public string Estado { get; set; }

        // Propiedades derivadas para mostrar en el DataGridView
        public string ClienteNombre { get => Cliente != null ? Cliente.NombreCompleto : ""; }
        public int CanchaNumero { get => Cancha != null ? Cancha.Numero : 0; }
    }
}

using System;
namespace Model
{
    public class Mesa
    {
        public int Id { get; set; }
        public int NumeroMesa { get; set; }
        public int Estado { get; set; } // 1 = Disponible, 2 = Reservada
        public int Capacidad { get; set; }
        public string Seccion { get; set; } = string.Empty;
        public decimal PrecioPorPersona { get; set; }

        // Campos de reserva (null cuando está Disponible)
        public string? IdentificacionCliente { get; set; }
        public string? NombreCliente { get; set; }
        public DateTime? FechaReserva { get; set; }
        public int? CantidadComensales { get; set; }
        public decimal? DepositoDeGarantia { get; set; }

        // Propiedad auxiliar para mostrar en UI
        public string EstadoTexto => Estado == 1 ? "Disponible" : "Reservada";
    }
}

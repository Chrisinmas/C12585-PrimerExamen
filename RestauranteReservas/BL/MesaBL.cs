using DA;
using Model;
using System;
using System.Collections.Generic;

namespace BL
{
    public class MesaBL
    {
        private readonly MesaDA _da = new MesaDA();

        public List<Mesa> ObtenerTodas() => _da.ObtenerTodas();
        public List<Mesa> ObtenerDisponibles() => _da.ObtenerPorEstado(1);
        public List<Mesa> ObtenerReservadas() => _da.ObtenerPorEstado(2);
        public Mesa? ObtenerPorId(int id) => _da.ObtenerPorId(id);

        public (bool ok, string mensaje) Agregar(Mesa mesa)
        {
            if (mesa.NumeroMesa <= 0)
                return (false, "El número de mesa debe ser mayor a 0.");
            if (mesa.Capacidad <= 0)
                return (false, "La capacidad debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(mesa.Seccion))
                return (false, "La sección es requerida.");
            if (mesa.PrecioPorPersona <= 0)
                return (false, "El precio por persona debe ser mayor a 0.");

            _da.Agregar(mesa);
            return (true, "Mesa registrada exitosamente.");
        }

        public (bool ok, string mensaje) Actualizar(Mesa mesa)
        {
            if (mesa.NumeroMesa <= 0)
                return (false, "El número de mesa debe ser mayor a 0.");
            if (mesa.Capacidad <= 0)
                return (false, "La capacidad debe ser mayor a 0.");
            if (string.IsNullOrWhiteSpace(mesa.Seccion))
                return (false, "La sección es requerida.");
            if (mesa.PrecioPorPersona <= 0)
                return (false, "El precio por persona debe ser mayor a 0.");

            _da.Actualizar(mesa);
            return (true, "Mesa actualizada exitosamente.");
        }

        public (bool ok, string mensaje) Reservar(Mesa mesa, string identificacion, string nombre, DateTime fecha, int comensales)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                return (false, "La identificación del cliente es requerida.");
            if (string.IsNullOrWhiteSpace(nombre))
                return (false, "El nombre del cliente es requerido.");
            if (fecha == default)
                return (false, "La fecha de reserva es requerida.");
            if (comensales <= 0)
                return (false, "La cantidad de comensales debe ser mayor a 0.");
            if (comensales > mesa.Capacidad)
                return (false, $"La cantidad de comensales supera la capacidad de la mesa ({mesa.Capacidad}).");

            mesa.IdentificacionCliente = identificacion;
            mesa.NombreCliente         = nombre;
            mesa.FechaReserva          = fecha;
            mesa.CantidadComensales    = comensales;
            mesa.DepositoDeGarantia    = CalcularDeposito(mesa.PrecioPorPersona, comensales);

            _da.Reservar(mesa);
            return (true, "Mesa reservada exitosamente.");
        }

        public (bool ok, string mensaje) Liberar(int id)
        {
            _da.Liberar(id);
            return (true, "Mesa liberada exitosamente.");
        }

        /// <summary>
        /// Calcula el depósito de garantía según la cantidad de comensales.
        /// Menos de 4 → 100% | De 4 a 7 → 75% | 8 o más → 50%
        /// </summary>
        public decimal CalcularDeposito(decimal precioPorPersona, int comensales)
        {
            if (comensales < 4)
                return precioPorPersona * comensales;
            else if (comensales < 8)
                return precioPorPersona * comensales * 0.75m;
            else
                return precioPorPersona * comensales * 0.50m;
        }
    }
}

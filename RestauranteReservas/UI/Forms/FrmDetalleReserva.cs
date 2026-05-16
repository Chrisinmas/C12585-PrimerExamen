using System;
using System.Windows.Forms;
using Model;

namespace UI
{
    public partial class FrmDetalleReserva : Form
    {
        private readonly Mesa _mesa;

        public FrmDetalleReserva(Mesa mesa)
        {
            InitializeComponent();
            _mesa = mesa;
        }

        private void FrmDetalleReserva_Load(object sender, EventArgs e)
        {
            lblNumeroMesa.Text    = $"N° Mesa: {_mesa.NumeroMesa}";
            lblEstado.Text        = $"Estado: Reservada";
            lblCapacidad.Text     = $"Capacidad: {_mesa.Capacidad} personas";
            lblSeccion.Text       = $"Sección: {_mesa.Seccion}";
            lblNombreCliente.Text = $"Nombre cliente: {_mesa.NombreCliente}";
            lblIdentificacion.Text = $"Identificación: {_mesa.IdentificacionCliente}";
            lblFechaReserva.Text  = $"Fecha de reserva: {_mesa.FechaReserva:dd/MM/yyyy}";
            lblComensales.Text    = $"Cantidad comensales: {_mesa.CantidadComensales}";
            lblDeposito.Text      = $"Monto depósito de garantía: ₡{_mesa.DepositoDeGarantia:N2}";
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BL;
using Model;

namespace UI
{
    public partial class FrmMesasReservadas : Form
    {
        private readonly MesaBL _mesaBL = new MesaBL();
        private List<Mesa> _reservadas = new();

        public FrmMesasReservadas()
        {
            InitializeComponent();
        }

        private void FrmMesasReservadas_Load(object sender, EventArgs e)
        {
            CargarReservas();
        }

        public void CargarReservas()
        {
            _reservadas = _mesaBL.ObtenerReservadas();
            FiltrarReservas();
        }

        private void FiltrarReservas()
        {
            var filtro = txtFiltro.Text.Trim().ToLower();
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _reservadas
                : _reservadas.Where(m => (m.NombreCliente ?? "").ToLower().Contains(filtro)).ToList();

            dgvReservas.DataSource = null;
            dgvReservas.DataSource = lista.Select(m => new
            {
                m.Id,
                NumeroMesa    = m.NumeroMesa,
                Estado        = "Reservada",
                Capacidad     = m.Capacidad,
                Sección       = m.Seccion,
                NombreCliente = m.NombreCliente,
                FechaReserva  = m.FechaReserva?.ToShortDateString(),
                Comensales    = m.CantidadComensales
            }).ToList();

            if (dgvReservas.Columns["Id"] != null)
                dgvReservas.Columns["Id"].Visible = false;
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e) => FiltrarReservas();

        private void btnLiberar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null) return;
            int id     = (int)dgvReservas.CurrentRow.Cells["Id"].Value;
            string nombre = dgvReservas.CurrentRow.Cells["NombreCliente"].Value?.ToString() ?? "";

            var confirm = MessageBox.Show(
                $"¿Desea liberar la mesa del cliente {nombre}?",
                "Confirmar liberación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = _mesaBL.Liberar(id);
            if (ok)
            {
                MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarReservas();
            }
        }

        private void btnDetalle_Click(object sender, EventArgs e)
        {
            if (dgvReservas.CurrentRow == null) return;
            int id = (int)dgvReservas.CurrentRow.Cells["Id"].Value;
            var mesa = _mesaBL.ObtenerPorId(id);
            if (mesa == null) return;

            using var frm = new FrmDetalleReserva(mesa);
            frm.ShowDialog();
        }
    }
}

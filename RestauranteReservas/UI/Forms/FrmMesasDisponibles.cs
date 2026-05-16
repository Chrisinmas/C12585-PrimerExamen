using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BL;
using Model;

namespace UI
{
    public partial class FrmMesasDisponibles : Form
    {
        private readonly MesaBL _mesaBL = new MesaBL();
        private List<Mesa> _mesas = new();

        public FrmMesasDisponibles()
        {
            InitializeComponent();
        }

        private void FrmMesasDisponibles_Load(object sender, EventArgs e)
        {
            CargarMesas();
        }

        public void CargarMesas()
        {
            _mesas = _mesaBL.ObtenerDisponibles();
            FiltrarMesas();
        }

        private void FiltrarMesas()
        {
            var filtro = txtFiltro.Text.Trim();
            var lista = string.IsNullOrWhiteSpace(filtro)
                ? _mesas
                : _mesas.Where(m => m.NumeroMesa.ToString().Contains(filtro)).ToList();

            dgvMesas.DataSource = null;
            dgvMesas.DataSource = lista.Select(m => new
            {
                m.Id,
                NumeroMesa = m.NumeroMesa,
                Estado = "Disponible",
                Capacidad = m.Capacidad,
                Sección = m.Seccion
            }).ToList();

            if (dgvMesas.Columns["Id"] != null)
                dgvMesas.Columns["Id"].Visible = false;
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e) => FiltrarMesas();

        private void btnReservar_Click(object sender, EventArgs e)
        {
            if (dgvMesas.CurrentRow == null) return;
            int id = (int)dgvMesas.CurrentRow.Cells["Id"].Value;
            var mesa = _mesaBL.ObtenerPorId(id);
            if (mesa == null) return;

            using var frm = new FrmReservar(mesa);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarMesas();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using BL;
using Model;

namespace UI
{
    public partial class FrmRegistroMesas : Form
    {
        private readonly MesaBL _mesaBL = new MesaBL();
        private List<Mesa> _mesas = new();

        public FrmRegistroMesas()
        {
            InitializeComponent();
        }

        private void FrmRegistroMesas_Load(object sender, EventArgs e)
        {
            CargarMesas();
        }

        private void CargarMesas()
        {
            _mesas = _mesaBL.ObtenerTodas();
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
                Estado = m.Estado == 1 ? "Disponible" : "Reservada",
                Capacidad = m.Capacidad,
                Sección = m.Seccion,
                PrecioPorPersona = m.PrecioPorPersona.ToString("C2")
            }).ToList();

            if (dgvMesas.Columns["Id"] != null)
                dgvMesas.Columns["Id"].Visible = false;
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            FiltrarMesas();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using var frm = new FrmMesa();
            if (frm.ShowDialog() == DialogResult.OK)
                CargarMesas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvMesas.CurrentRow == null) return;
            int id = (int)dgvMesas.CurrentRow.Cells["Id"].Value;
            var mesa = _mesaBL.ObtenerPorId(id);
            if (mesa == null) return;

            using var frm = new FrmMesa(mesa);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarMesas();
        }
    }
}

using System;
using System.Windows.Forms;
using BL;
using Model;

namespace UI
{
    public partial class FrmReservar : Form
    {
        private readonly MesaBL _mesaBL = new MesaBL();
        private readonly Mesa _mesa;

        public FrmReservar(Mesa mesa)
        {
            InitializeComponent();
            _mesa = mesa;
        }

        private void FrmReservar_Load(object sender, EventArgs e)
        {
            lblMesaInfo.Text = $"Mesa N° {_mesa.NumeroMesa} | Sección: {_mesa.Seccion} | Capacidad: {_mesa.Capacidad} personas | ₡{_mesa.PrecioPorPersona:N2} por persona";
            dtpFechaReserva.Value = DateTime.Today;
            ActualizarDeposito();
        }

        private void numComensales_ValueChanged(object sender, EventArgs e)
        {
            ActualizarDeposito();
        }

        private void ActualizarDeposito()
        {
            int comensales = (int)numComensales.Value;
            decimal deposito = _mesaBL.CalcularDeposito(_mesa.PrecioPorPersona, comensales);
            lblDeposito.Text = $"Monto depósito de garantía: ₡{deposito:N2}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            var (ok, msg) = _mesaBL.Reservar(
                _mesa,
                txtIdentificacion.Text.Trim(),
                txtNombreCliente.Text.Trim(),
                dtpFechaReserva.Value.Date,
                (int)numComensales.Value
            );

            if (ok)
            {
                MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtIdentificacion.Text))
            {
                MessageBox.Show("La identificación del cliente es requerida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIdentificacion.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombreCliente.Text))
            {
                MessageBox.Show("El nombre del cliente es requerido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCliente.Focus();
                return false;
            }
            if (numComensales.Value <= 0)
            {
                MessageBox.Show("La cantidad de comensales debe ser mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numComensales.Focus();
                return false;
            }
            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

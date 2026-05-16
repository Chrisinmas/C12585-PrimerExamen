using System;
using System.Windows.Forms;
using BL;
using Model;

namespace UI
{
    public partial class FrmMesa : Form
    {
        private readonly MesaBL _mesaBL = new MesaBL();
        private readonly Mesa? _mesaEditar;
        private readonly bool _esEdicion;

        // Agregar
        public FrmMesa()
        {
            InitializeComponent();
            _esEdicion = false;
            this.Text = "Agregar Mesa";
            lblTitulo.Text = "Agregar Mesa";
        }

        // Editar
        public FrmMesa(Mesa mesa)
        {
            InitializeComponent();
            _mesaEditar = mesa;
            _esEdicion = true;
            this.Text = "Editar Mesa";
            lblTitulo.Text = "Editar Mesa";
        }

        private void FrmMesa_Load(object sender, EventArgs e)
        {
            if (_esEdicion && _mesaEditar != null)
            {
                txtNumeroMesa.Text = _mesaEditar.NumeroMesa.ToString();
                txtCapacidad.Text = _mesaEditar.Capacidad.ToString();
                txtSeccion.Text = _mesaEditar.Seccion;
                // Importante: se asigna siempre para evitar bug al no modificar
                txtPrecioPorPersona.Text = _mesaEditar.PrecioPorPersona.ToString("F2");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            var mesa = new Mesa
            {
                NumeroMesa = int.Parse(txtNumeroMesa.Text.Trim()),
                Capacidad = int.Parse(txtCapacidad.Text.Trim()),
                Seccion = txtSeccion.Text.Trim(),
                // Se parsea siempre del TextBox, aunque no se haya modificado
                PrecioPorPersona = decimal.Parse(txtPrecioPorPersona.Text.Trim())
            };

            (bool ok, string msg) resultado;

            if (_esEdicion && _mesaEditar != null)
            {
                mesa.Id = _mesaEditar.Id;
                resultado = _mesaBL.Actualizar(mesa);
            }
            else
            {
                resultado = _mesaBL.Agregar(mesa);
            }

            if (resultado.ok)
            {
                MessageBox.Show(resultado.msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado.msg, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNumeroMesa.Text) || !int.TryParse(txtNumeroMesa.Text, out int numMesa) || numMesa <= 0)
            {
                MessageBox.Show("El número de mesa es requerido y debe ser un número mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroMesa.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCapacidad.Text) || !int.TryParse(txtCapacidad.Text, out int cap) || cap <= 0)
            {
                MessageBox.Show("La capacidad es requerida y debe ser un número mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCapacidad.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSeccion.Text))
            {
                MessageBox.Show("La sección es requerida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSeccion.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPrecioPorPersona.Text) || !decimal.TryParse(txtPrecioPorPersona.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("El precio por persona es requerido y debe ser mayor a 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioPorPersona.Focus();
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

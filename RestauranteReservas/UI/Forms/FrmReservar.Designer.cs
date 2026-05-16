namespace UI
{
    partial class FrmReservar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblMesaInfo;
        private System.Windows.Forms.Label lblIdentificacion;
        private System.Windows.Forms.TextBox txtIdentificacion;
        private System.Windows.Forms.Label lblNombreCliente;
        private System.Windows.Forms.TextBox txtNombreCliente;
        private System.Windows.Forms.Label lblFechaReserva;
        private System.Windows.Forms.DateTimePicker dtpFechaReserva;
        private System.Windows.Forms.Label lblComensales;
        private System.Windows.Forms.NumericUpDown numComensales;
        private System.Windows.Forms.Label lblDeposito;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblMesaInfo = new System.Windows.Forms.Label();
            this.lblIdentificacion = new System.Windows.Forms.Label();
            this.txtIdentificacion = new System.Windows.Forms.TextBox();
            this.lblNombreCliente = new System.Windows.Forms.Label();
            this.txtNombreCliente = new System.Windows.Forms.TextBox();
            this.lblFechaReserva = new System.Windows.Forms.Label();
            this.dtpFechaReserva = new System.Windows.Forms.DateTimePicker();
            this.lblComensales = new System.Windows.Forms.Label();
            this.numComensales = new System.Windows.Forms.NumericUpDown();
            this.lblDeposito = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numComensales)).BeginInit();
            this.SuspendLayout();

            int col1 = 20, col2 = 200, ancho = 270, altoCtrl = 27, margen = 48, inicio = 90;

            // lblTitulo
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(col1, 12);
            this.lblTitulo.Size = new System.Drawing.Size(500, 30);
            this.lblTitulo.Text = "Reservar Mesa";

            // lblMesaInfo
            this.lblMesaInfo.BackColor = System.Drawing.Color.FromArgb(230, 245, 255);
            this.lblMesaInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblMesaInfo.Location = new System.Drawing.Point(col1, 48);
            this.lblMesaInfo.Size = new System.Drawing.Size(520, 30);
            this.lblMesaInfo.Text = "";
            this.lblMesaInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblIdentificacion
            this.lblIdentificacion.Location = new System.Drawing.Point(col1, inicio);
            this.lblIdentificacion.Size = new System.Drawing.Size(175, altoCtrl);
            this.lblIdentificacion.Text = "Identificación cliente: *";
            this.lblIdentificacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtIdentificacion
            this.txtIdentificacion.Location = new System.Drawing.Point(col2, inicio);
            this.txtIdentificacion.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblNombreCliente
            this.lblNombreCliente.Location = new System.Drawing.Point(col1, inicio + margen);
            this.lblNombreCliente.Size = new System.Drawing.Size(175, altoCtrl);
            this.lblNombreCliente.Text = "Nombre del cliente: *";
            this.lblNombreCliente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // txtNombreCliente
            this.txtNombreCliente.Location = new System.Drawing.Point(col2, inicio + margen);
            this.txtNombreCliente.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblFechaReserva
            this.lblFechaReserva.Location = new System.Drawing.Point(col1, inicio + margen * 2);
            this.lblFechaReserva.Size = new System.Drawing.Size(175, altoCtrl);
            this.lblFechaReserva.Text = "Fecha de reserva: *";
            this.lblFechaReserva.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // dtpFechaReserva
            this.dtpFechaReserva.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaReserva.Location = new System.Drawing.Point(col2, inicio + margen * 2);
            this.dtpFechaReserva.Size = new System.Drawing.Size(ancho, altoCtrl);

            // lblComensales
            this.lblComensales.Location = new System.Drawing.Point(col1, inicio + margen * 3);
            this.lblComensales.Size = new System.Drawing.Size(175, altoCtrl);
            this.lblComensales.Text = "Cantidad comensales: *";
            this.lblComensales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // numComensales
            this.numComensales.Location = new System.Drawing.Point(col2, inicio + margen * 3);
            this.numComensales.Minimum = 1;
            this.numComensales.Maximum = 100;
            this.numComensales.Value = 1;
            this.numComensales.Size = new System.Drawing.Size(ancho, altoCtrl);
            this.numComensales.ValueChanged += new System.EventHandler(this.numComensales_ValueChanged);

            // lblDeposito
            this.lblDeposito.BackColor = System.Drawing.Color.FromArgb(220, 255, 220);
            this.lblDeposito.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDeposito.Location = new System.Drawing.Point(col1, inicio + margen * 4);
            this.lblDeposito.Size = new System.Drawing.Size(520, 35);
            this.lblDeposito.Text = "Monto depósito de garantía: ₡0.00";
            this.lblDeposito.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Location = new System.Drawing.Point(col1, inicio + margen * 5);
            this.btnGuardar.Size = new System.Drawing.Size(120, 35);
            this.btnGuardar.Text = "💾 Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.BackColor = System.Drawing.Color.Gray;
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(col1 + 130, inicio + margen * 5);
            this.btnCancelar.Size = new System.Drawing.Size(120, 35);
            this.btnCancelar.Text = "❌ Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // FrmReservar
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, inicio + margen * 5 + 70);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblMesaInfo);
            this.Controls.Add(this.lblIdentificacion);
            this.Controls.Add(this.txtIdentificacion);
            this.Controls.Add(this.lblNombreCliente);
            this.Controls.Add(this.txtNombreCliente);
            this.Controls.Add(this.lblFechaReserva);
            this.Controls.Add(this.dtpFechaReserva);
            this.Controls.Add(this.lblComensales);
            this.Controls.Add(this.numComensales);
            this.Controls.Add(this.lblDeposito);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmReservar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reservar Mesa";
            this.Load += new System.EventHandler(this.FrmReservar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numComensales)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
